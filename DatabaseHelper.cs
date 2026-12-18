using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace HotelManagementSystem
{
    public static class DatabaseHelper
    {
        private static string _testConnectionString = null;
        private static string _resolvedConnectionString;

        public static void SetConnectionStringForTesting(string connectionString)
        {
            _testConnectionString = connectionString;
        }

        public static void ResetConnectionString()
        {
            _testConnectionString = null;
        }

        public static string ConnectionString => _testConnectionString ?? _resolvedConnectionString;

        private static readonly string _mahaConnProbe = @"Data Source=MAHA;Initial Catalog=HotelManagementDB;Integrated Security=True;TrustServerCertificate=True;Pooling=true;Max Pool Size=100;Connection Timeout=2;";
        private static readonly string _mahaConn = @"Data Source=MAHA;Initial Catalog=HotelManagementDB;Integrated Security=True;TrustServerCertificate=True;Pooling=true;Max Pool Size=100;Connection Timeout=30;";
        private static readonly string _localDbConnProbe = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=HotelManagementDB;Integrated Security=True;TrustServerCertificate=True;Pooling=true;Max Pool Size=100;Connection Timeout=2;";
        private static readonly string _localDbConn = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=HotelManagementDB;Integrated Security=True;TrustServerCertificate=True;Pooling=true;Max Pool Size=100;Connection Timeout=30;";

        static DatabaseHelper()
        {
            // Prefer the local machine's server first to avoid multi-second network timeouts on startup
            bool isMahaHost = string.Equals(Environment.MachineName, "MAHA", StringComparison.OrdinalIgnoreCase);
            string firstProbe = isMahaHost ? _mahaConnProbe : _localDbConnProbe;
            string firstFull  = isMahaHost ? _mahaConn      : _localDbConn;
            string secondFull = isMahaHost ? _localDbConn   : _mahaConn;

            try
            {
                using (var conn = new SqlConnection(firstProbe))
                {
                    conn.Open();
                }
                _resolvedConnectionString = firstFull;
            }
            catch
            {
                _resolvedConnectionString = secondFull;
            }

            try { RunMigrations(); } catch { }
            try { SeedRooms();    } catch { }
        }

        /// <summary>Triggers static initialization and connection pool warm-up without blocking UI.</summary>
        public static void WarmUp()
        {
            // Accessing ConnectionString ensures the static constructor has completed
            _ = ConnectionString;
        }

        // ══════════════════════════════════════════════════════════════════
        //  Migrations – run once per session, idempotent
        // ══════════════════════════════════════════════════════════════════
        public static void RunMigrations()
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();

                // Fast-path check: skip all DDL/DML batches if schema and seed data are already up to date
                using (var checkCmd = new SqlCommand(@"
                    SELECT CASE WHEN OBJECT_ID('Rooms','U') IS NOT NULL
                                 AND OBJECT_ID('Technicians','U') IS NOT NULL
                                 AND OBJECT_ID('Users','U') IS NOT NULL
                                 AND OBJECT_ID('Packages','U') IS NOT NULL
                                 AND OBJECT_ID('Services','U') IS NOT NULL
                                 AND OBJECT_ID('Guests','U') IS NOT NULL
                                 AND OBJECT_ID('Bookings','U') IS NOT NULL
                                 AND OBJECT_ID('BookingGuests','U') IS NOT NULL
                                 AND OBJECT_ID('Companions','U') IS NOT NULL
                                 AND OBJECT_ID('MaintenanceRequests','U') IS NOT NULL
                                 AND OBJECT_ID('EmployeeLog','U') IS NOT NULL
                                 AND OBJECT_ID('HotelSettings','U') IS NOT NULL
                                 AND COL_LENGTH('Services','ServiceID') IS NOT NULL
                                 AND COL_LENGTH('Guests','FirstName') IS NOT NULL
                                 AND COL_LENGTH('Users','FirstName') IS NOT NULL
                                 AND COL_LENGTH('Companions','FirstName') IS NOT NULL
                                 AND COL_LENGTH('BookingGuests','FirstName') IS NOT NULL
                                 AND COL_LENGTH('Bookings','ActualCheckIn') IS NOT NULL
                                 AND COL_LENGTH('Bookings','PaymentMethod') IS NULL
                                 AND EXISTS (SELECT 1 FROM Packages WHERE PackageName = N'[إقامة كاملة - Full Board]')
                                 AND NOT EXISTS (SELECT 1 FROM Guests WHERE FirstName IS NULL OR FirstName = '')
                                 AND NOT EXISTS (SELECT 1 FROM Users WHERE FirstName IS NULL OR FirstName = '')
                                 AND NOT EXISTS (SELECT 1 FROM Companions WHERE FirstName IS NULL OR FirstName = '')
                                 AND NOT EXISTS (SELECT 1 FROM BookingGuests WHERE FirstName IS NULL OR FirstName = '')
                            THEN 1 ELSE 0 END;", conn))
                {
                    checkCmd.CommandTimeout = 10;
                    if (Convert.ToInt32(checkCmd.ExecuteScalar()) == 1)
                    {
                        return;
                    }
                }
                ExecuteBatch(conn, @"
                    IF OBJECT_ID('Rooms','U') IS NULL
                    CREATE TABLE Rooms (
                        RoomNumber    INT PRIMARY KEY,
                        RoomType      NVARCHAR(100) NOT NULL,
                        PricePerNight DECIMAL(18,2) NOT NULL DEFAULT 0,
                        Status        NVARCHAR(50)  NOT NULL
                    );");

                ExecuteBatch(conn, @"
                    IF OBJECT_ID('Technicians','U') IS NULL
                    BEGIN
                        CREATE TABLE Technicians (
                            TechnicianPassport VARCHAR(50)   PRIMARY KEY,
                            TechnicianName     NVARCHAR(200) NOT NULL,
                            TechnicianPhone    VARCHAR(20)   NOT NULL,
                            Specialization     NVARCHAR(100) NOT NULL
                        );
                        INSERT INTO Technicians (TechnicianPassport, TechnicianName, TechnicianPhone, Specialization) VALUES
                            ('PASS-TECH-111',N'الفني سليم','0912222222',N'تكييف'),
                            ('PASS-TECH-222',N'الفني خالد','0913333333',N'كهرباء'),
                            ('PASS-TECH-333',N'الفني عماد','0914444444',N'سباكة'),
                            ('PASS-TECH-444',N'الفني فرج','0915555555',N'نجارة');
                    END");

                ExecuteBatch(conn, @"
                    IF OBJECT_ID('Users','U') IS NULL
                    BEGIN
                        CREATE TABLE Users (
                            PassportNumber VARCHAR(50)   PRIMARY KEY,
                            FullName       NVARCHAR(400) NOT NULL,
                            Username       NVARCHAR(200) NOT NULL UNIQUE,
                            Password       NVARCHAR(200) NOT NULL,
                            Role           NVARCHAR(100) NOT NULL,
                            PhoneNumber    VARCHAR(50)   NOT NULL,
                            IsActive       BIT           NOT NULL DEFAULT 1
                        );
                        INSERT INTO Users (PassportNumber, FullName, Username, Password, Role, PhoneNumber, IsActive) VALUES
                            (N'PASS-ADMIN-999',N'مدير النظام العام',N'admin',N'123',N'Admin',N'0910000000',1),
                            (N'PASS-RECEP-111',N'موظف استقبال الفندق',N'recep',N'123',N'Receptionist',N'0920000000',1),
                            (N'PASS-MAINT-222',N'مشرف الصيانة العام',N'maint',N'123',N'Maintenance',N'0930000000',1);
                    END");

                ExecuteBatch(conn, @"
                    IF OBJECT_ID('Packages','U') IS NULL
                    BEGIN
                        CREATE TABLE Packages (
                            PackageName NVARCHAR(200)  PRIMARY KEY,
                            BasePrice   DECIMAL(18,2)  NOT NULL DEFAULT 0,
                            Description NVARCHAR(1000) NOT NULL
                        );
                    END
                    
                    IF NOT EXISTS (SELECT 1 FROM Packages WHERE PackageName = N'[إقامة فقط - Room Only]')
                        INSERT INTO Packages VALUES (N'[إقامة فقط - Room Only]', 0.00, N'إقامة سكنية فقط بدون وجبات');
                    IF NOT EXISTS (SELECT 1 FROM Packages WHERE PackageName = N'[فطور فقط - Bed & Breakfast]')
                        INSERT INTO Packages VALUES (N'[فطور فقط - Bed & Breakfast]', 20.00, N'وجبة الإفطار الصباحية يومياً');
                    IF NOT EXISTS (SELECT 1 FROM Packages WHERE PackageName = N'[نصف إقامة - Half Board]')
                        INSERT INTO Packages VALUES (N'[نصف إقامة - Half Board]', 45.00, N'فطور وعشاء يومياً');
                    IF NOT EXISTS (SELECT 1 FROM Packages WHERE PackageName = N'[إقامة كاملة - Full Board]')
                        INSERT INTO Packages VALUES (N'[إقامة كاملة - Full Board]', 70.00, N'الوجبات الثلاث يومياً');
                ");

                // Services – with ServiceID as identity
                ExecuteBatch(conn, @"
                    IF OBJECT_ID('Services','U') IS NULL
                    BEGIN
                        CREATE TABLE Services (
                            ServiceID   INT           IDENTITY(1,1) PRIMARY KEY,
                            ServiceName NVARCHAR(200) NOT NULL UNIQUE,
                            Price       DECIMAL(18,2) NOT NULL DEFAULT 0,
                            Description NVARCHAR(1000) NOT NULL
                        );
                        INSERT INTO Services (ServiceName, Price, Description) VALUES
                            (N'الجيم Gym',30.00,N'صالة الألعاب الرياضية مع مدرب خاص'),
                            (N'المسبح Pool',20.00,N'دخول المسبح طوال اليوم'),
                            (N'خدمة الغرف Room Service',50.00,N'توصيل الوجبات للغرفة 24 ساعة'),
                            (N'غسيل الملابس Laundry',15.00,N'غسيل وكي وتوصيل الملابس');
                    END
                    ELSE
                    BEGIN
                        -- Add ServiceID column if missing (for older installations)
                        IF NOT EXISTS (
                            SELECT 1 FROM sys.columns
                            WHERE object_id = OBJECT_ID(N'Services') AND name = N'ServiceID'
                        )
                        BEGIN
                            EXEC('ALTER TABLE Services ADD ServiceID INT NULL;');
                            EXEC('
                            WITH Num AS (
                                SELECT ServiceName,
                                       ROW_NUMBER() OVER (ORDER BY ServiceName) AS rn
                                FROM Services
                            )
                            UPDATE s SET s.ServiceID = n.rn
                            FROM Services s JOIN Num n ON s.ServiceName = n.ServiceName;
                            ');
                            EXEC('ALTER TABLE Services ALTER COLUMN ServiceID INT NOT NULL;');
                        END
                    END");

                ExecuteBatch(conn, @"
                    IF OBJECT_ID('Guests','U') IS NULL
                    BEGIN
                        CREATE TABLE Guests (
                            PassportNumber VARCHAR(50)   PRIMARY KEY,
                            FullName       NVARCHAR(300) NOT NULL,
                            Gender         NVARCHAR(20)  NOT NULL,
                            Phone          VARCHAR(20)   NOT NULL
                        );
                        INSERT INTO Guests (PassportNumber, FullName, Gender, Phone) VALUES
                            (N'A123456',N'أحمد خالد محمد',N'ذكر',N'0912345678'),
                            (N'C112233',N'سليمان عبد الله علي',N'ذكر',N'0923344556');
                    END");

                ExecuteBatch(conn, @"
                    IF OBJECT_ID('Bookings','U') IS NULL
                    BEGIN
                        CREATE TABLE Bookings (
                            GuestPassport          VARCHAR(50)    NOT NULL,
                            BookingTimestamp       DATETIME2(7)   NOT NULL,
                            BookingRef             NVARCHAR(200)  NOT NULL,
                            CheckIn                DATETIME2(3)   NOT NULL,
                            CheckOut               DATETIME2(3)   NOT NULL,
                            TotalAmount            DECIMAL(18,2)  NOT NULL DEFAULT 0,
                            Status                 NVARCHAR(100)  NOT NULL,
                            MealPlan               NVARCHAR(200)  NOT NULL,
                            SelectedServices       NVARCHAR(1000) NOT NULL,
                            CreatedByPassportNumber VARCHAR(50)   NOT NULL,
                            CONSTRAINT PK_Bookings PRIMARY KEY (GuestPassport, BookingTimestamp)
                        );
                    END");

                // Ensure DATETIME2 columns are correct type
                try
                {
                    ExecuteBatch(conn, @"
                        IF OBJECT_ID('Bookings','U') IS NOT NULL
                        BEGIN
                            ALTER TABLE Bookings ALTER COLUMN CheckIn  DATETIME2(3) NOT NULL;
                            ALTER TABLE Bookings ALTER COLUMN CheckOut DATETIME2(3) NOT NULL;
                        END");
                }
                catch { }

                ExecuteBatch(conn, @"
                    IF OBJECT_ID('BookingGuests','U') IS NULL
                    CREATE TABLE BookingGuests (
                        GuestPassport       VARCHAR(50)    NOT NULL,
                        BookingTimestamp    DATETIME2(7)   NOT NULL,
                        RoomNumber          INT            NOT NULL,
                        GuestPassportNumber VARCHAR(50)    NOT NULL,
                        FullName            NVARCHAR(150)  NOT NULL,
                        PhoneNumber         VARCHAR(50)    NOT NULL,
                        Gender              NVARCHAR(20)   NOT NULL,
                        Relation            NVARCHAR(50)   NOT NULL,
                        MarriageDocNumber   NVARCHAR(100)  NOT NULL,
                        BookingRef          NVARCHAR(200)  NOT NULL,
                        CONSTRAINT PK_BookingGuests PRIMARY KEY
                            (GuestPassport, BookingTimestamp, RoomNumber, GuestPassportNumber)
                    );");

                ExecuteBatch(conn, @"
                    IF OBJECT_ID('Companions','U') IS NULL
                    BEGIN
                        CREATE TABLE Companions (
                            CompanionPassport VARCHAR(50)   PRIMARY KEY,
                            GuestPassport     VARCHAR(50)   NOT NULL,
                            BookingTimestamp  DATETIME2(7)  NOT NULL,
                            FullName          NVARCHAR(300) NOT NULL,
                            Gender            NVARCHAR(20)  NOT NULL
                        );
                        INSERT INTO Companions (CompanionPassport, GuestPassport, BookingTimestamp, FullName, Gender) VALUES
                            (N'B987654',N'A123456',SYSUTCDATETIME(),N'سارة أحمد خالد',N'أنثى');
                    END");

                ExecuteBatch(conn, @"
                    IF OBJECT_ID('MaintenanceRequests','U') IS NULL
                    CREATE TABLE MaintenanceRequests (
                        RoomNumber                  NVARCHAR(200) NOT NULL,
                        RequestTimestamp            DATETIME2(7)  NOT NULL,
                        IssueType                   NVARCHAR(200) NOT NULL,
                        Description                 NVARCHAR(MAX) NOT NULL,
                        Priority                    NVARCHAR(100) NOT NULL,
                        Status                      NVARCHAR(100) NOT NULL,
                        AssignedTechnicianPassport  VARCHAR(50)   NOT NULL,
                        CONSTRAINT PK_MaintenanceRequests PRIMARY KEY (RoomNumber, RequestTimestamp)
                    );");

                ExecuteBatch(conn, @"
                    IF OBJECT_ID('EmployeeLog','U') IS NULL
                    CREATE TABLE EmployeeLog (
                        EmployeePassport VARCHAR(50)   NOT NULL,
                        LogTimestamp     DATETIME2(7)  NOT NULL,
                        ActionName       NVARCHAR(200) NOT NULL,
                        EmployeeName     NVARCHAR(200) NOT NULL,
                        TableName        VARCHAR(50)   NOT NULL,
                        ActionDetails    NVARCHAR(MAX) NOT NULL,
                        CONSTRAINT PK_EmployeeLog PRIMARY KEY (EmployeePassport, LogTimestamp, ActionName)
                    );");

                ExecuteBatch(conn, @"
                    IF OBJECT_ID('HotelSettings','U') IS NULL
                    BEGIN
                        CREATE TABLE HotelSettings (
                            HotelName NVARCHAR(300) PRIMARY KEY,
                            Address   NVARCHAR(MAX) NOT NULL,
                            Phone     NVARCHAR(100) NOT NULL,
                            Email     NVARCHAR(200) NOT NULL
                        );
                        INSERT INTO HotelSettings VALUES
                            (N'فندق السرايا',N'شارع النخيل الرئيسي، طرابلس، ليبيا',
                             N'+218 91 123 4567',N'info@sarayahotel.ly');
                    END");

                // Split names and actual check-in/out timestamps migrations
                ExecuteBatch(conn, @"
                    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Guests') AND name = 'FirstName')
                    BEGIN
                        ALTER TABLE Guests ADD FirstName NVARCHAR(100) NULL, FatherName NVARCHAR(100) NULL, LastName NVARCHAR(100) NULL;
                    END

                    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Users') AND name = 'FirstName')
                    BEGIN
                        ALTER TABLE Users ADD FirstName NVARCHAR(100) NULL, FatherName NVARCHAR(100) NULL, LastName NVARCHAR(100) NULL;
                    END

                    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Companions') AND name = 'FirstName')
                    BEGIN
                        ALTER TABLE Companions ADD FirstName NVARCHAR(100) NULL, FatherName NVARCHAR(100) NULL, LastName NVARCHAR(100) NULL;
                    END

                    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('BookingGuests') AND name = 'FirstName')
                    BEGIN
                        ALTER TABLE BookingGuests ADD FirstName NVARCHAR(100) NULL, FatherName NVARCHAR(100) NULL, LastName NVARCHAR(100) NULL;
                    END

                    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Bookings') AND name = 'ActualCheckIn')
                    BEGIN
                        ALTER TABLE Bookings ADD ActualCheckIn DATETIME2(3) NULL, ActualCheckOut DATETIME2(3) NULL;
                    END

                    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Bookings') AND name = 'PaymentMethod')
                    BEGIN
                        DECLARE @ConstraintName NVARCHAR(200);
                        SELECT @ConstraintName = name
                        FROM sys.default_constraints
                        WHERE parent_object_id = OBJECT_ID('Bookings')
                          AND parent_column_id = COLUMNPROPERTY(OBJECT_ID('Bookings'), 'PaymentMethod', 'ColumnId');

                        IF @ConstraintName IS NOT NULL
                        BEGIN
                            EXEC('ALTER TABLE Bookings DROP CONSTRAINT ' + @ConstraintName);
                        END;

                        ALTER TABLE Bookings DROP COLUMN PaymentMethod;
                    END
                ");

                // Populate split name columns dynamically by splitting FullName by spaces
                ExecuteBatch(conn, @"
                    -- Migrate Guests names
                    UPDATE Guests
                    SET 
                        FirstName = CASE 
                            WHEN CHARINDEX(' ', LTRIM(RTRIM(FullName))) > 0 THEN SUBSTRING(LTRIM(RTRIM(FullName)), 1, CHARINDEX(' ', LTRIM(RTRIM(FullName))) - 1)
                            ELSE LTRIM(RTRIM(FullName)) 
                        END,
                        LastName = CASE 
                            WHEN CHARINDEX(' ', REVERSE(LTRIM(RTRIM(FullName)))) > 0 THEN REVERSE(SUBSTRING(REVERSE(LTRIM(RTRIM(FullName))), 1, CHARINDEX(' ', REVERSE(LTRIM(RTRIM(FullName)))) - 1))
                            ELSE '' 
                        END,
                        FatherName = CASE 
                            WHEN CHARINDEX(' ', LTRIM(RTRIM(FullName))) > 0 AND CHARINDEX(' ', LTRIM(RTRIM(FullName)), CHARINDEX(' ', LTRIM(RTRIM(FullName))) + 1) > 0 
                            THEN SUBSTRING(LTRIM(RTRIM(FullName)), CHARINDEX(' ', LTRIM(RTRIM(FullName))) + 1, LEN(LTRIM(RTRIM(FullName))) - CHARINDEX(' ', LTRIM(RTRIM(FullName))) - CHARINDEX(' ', REVERSE(LTRIM(RTRIM(FullName)))))
                            WHEN CHARINDEX(' ', LTRIM(RTRIM(FullName))) > 0 THEN SUBSTRING(LTRIM(RTRIM(FullName)), CHARINDEX(' ', LTRIM(RTRIM(FullName))) + 1, LEN(LTRIM(RTRIM(FullName))))
                            ELSE '' 
                        END
                    WHERE FirstName IS NULL OR FirstName = '';

                    -- Migrate Users names
                    UPDATE Users
                    SET 
                        FirstName = CASE 
                            WHEN CHARINDEX(' ', LTRIM(RTRIM(FullName))) > 0 THEN SUBSTRING(LTRIM(RTRIM(FullName)), 1, CHARINDEX(' ', LTRIM(RTRIM(FullName))) - 1)
                            ELSE LTRIM(RTRIM(FullName)) 
                        END,
                        LastName = CASE 
                            WHEN CHARINDEX(' ', REVERSE(LTRIM(RTRIM(FullName)))) > 0 THEN REVERSE(SUBSTRING(REVERSE(LTRIM(RTRIM(FullName))), 1, CHARINDEX(' ', REVERSE(LTRIM(RTRIM(FullName)))) - 1))
                            ELSE '' 
                        END,
                        FatherName = CASE 
                            WHEN CHARINDEX(' ', LTRIM(RTRIM(FullName))) > 0 AND CHARINDEX(' ', LTRIM(RTRIM(FullName)), CHARINDEX(' ', LTRIM(RTRIM(FullName))) + 1) > 0 
                            THEN SUBSTRING(LTRIM(RTRIM(FullName)), CHARINDEX(' ', LTRIM(RTRIM(FullName))) + 1, LEN(LTRIM(RTRIM(FullName))) - CHARINDEX(' ', LTRIM(RTRIM(FullName))) - CHARINDEX(' ', REVERSE(LTRIM(RTRIM(FullName)))))
                            WHEN CHARINDEX(' ', LTRIM(RTRIM(FullName))) > 0 THEN SUBSTRING(LTRIM(RTRIM(FullName)), CHARINDEX(' ', LTRIM(RTRIM(FullName))) + 1, LEN(LTRIM(RTRIM(FullName))))
                            ELSE '' 
                        END
                    WHERE FirstName IS NULL OR FirstName = '';

                    -- Migrate Companions names
                    UPDATE Companions
                    SET 
                        FirstName = CASE 
                            WHEN CHARINDEX(' ', LTRIM(RTRIM(FullName))) > 0 THEN SUBSTRING(LTRIM(RTRIM(FullName)), 1, CHARINDEX(' ', LTRIM(RTRIM(FullName))) - 1)
                            ELSE LTRIM(RTRIM(FullName)) 
                        END,
                        LastName = CASE 
                            WHEN CHARINDEX(' ', REVERSE(LTRIM(RTRIM(FullName)))) > 0 THEN REVERSE(SUBSTRING(REVERSE(LTRIM(RTRIM(FullName))), 1, CHARINDEX(' ', REVERSE(LTRIM(RTRIM(FullName)))) - 1))
                            ELSE '' 
                        END,
                        FatherName = CASE 
                            WHEN CHARINDEX(' ', LTRIM(RTRIM(FullName))) > 0 AND CHARINDEX(' ', LTRIM(RTRIM(FullName)), CHARINDEX(' ', LTRIM(RTRIM(FullName))) + 1) > 0 
                            THEN SUBSTRING(LTRIM(RTRIM(FullName)), CHARINDEX(' ', LTRIM(RTRIM(FullName))) + 1, LEN(LTRIM(RTRIM(FullName))) - CHARINDEX(' ', LTRIM(RTRIM(FullName))) - CHARINDEX(' ', REVERSE(LTRIM(RTRIM(FullName)))))
                            WHEN CHARINDEX(' ', LTRIM(RTRIM(FullName))) > 0 THEN SUBSTRING(LTRIM(RTRIM(FullName)), CHARINDEX(' ', LTRIM(RTRIM(FullName))) + 1, LEN(LTRIM(RTRIM(FullName))))
                            ELSE '' 
                        END
                    WHERE FirstName IS NULL OR FirstName = '';

                    -- Migrate BookingGuests names
                    UPDATE BookingGuests
                    SET 
                        FirstName = CASE 
                            WHEN CHARINDEX(' ', LTRIM(RTRIM(FullName))) > 0 THEN SUBSTRING(LTRIM(RTRIM(FullName)), 1, CHARINDEX(' ', LTRIM(RTRIM(FullName))) - 1)
                            ELSE LTRIM(RTRIM(FullName)) 
                        END,
                        LastName = CASE 
                            WHEN CHARINDEX(' ', REVERSE(LTRIM(RTRIM(FullName)))) > 0 THEN REVERSE(SUBSTRING(REVERSE(LTRIM(RTRIM(FullName))), 1, CHARINDEX(' ', REVERSE(LTRIM(RTRIM(FullName)))) - 1))
                            ELSE '' 
                        END,
                        FatherName = CASE 
                            WHEN CHARINDEX(' ', LTRIM(RTRIM(FullName))) > 0 AND CHARINDEX(' ', LTRIM(RTRIM(FullName)), CHARINDEX(' ', LTRIM(RTRIM(FullName))) + 1) > 0 
                            THEN SUBSTRING(LTRIM(RTRIM(FullName)), CHARINDEX(' ', LTRIM(RTRIM(FullName))) + 1, LEN(LTRIM(RTRIM(FullName))) - CHARINDEX(' ', LTRIM(RTRIM(FullName))) - CHARINDEX(' ', REVERSE(LTRIM(RTRIM(FullName)))))
                            WHEN CHARINDEX(' ', LTRIM(RTRIM(FullName))) > 0 THEN SUBSTRING(LTRIM(RTRIM(FullName)), CHARINDEX(' ', LTRIM(RTRIM(FullName))) + 1, LEN(LTRIM(RTRIM(FullName))))
                            ELSE '' 
                        END
                    WHERE FirstName IS NULL OR FirstName = '';
                ");
            }
        }

        // ══════════════════════════════════════════════════════════════════
        //  SeedRooms – ONE single bulk query instead of 192 queries
        // ══════════════════════════════════════════════════════════════════
        public static void SeedRooms()
        {
            try
            {
                var ok = ExecuteScalar(@"
                    SELECT CASE WHEN (SELECT COUNT(*) FROM Rooms) = 72
                                 AND NOT EXISTS (SELECT 1 FROM Rooms WHERE RoomNumber >= 700)
                                 AND NOT EXISTS (SELECT 1 FROM Rooms WHERE RoomType NOT IN (
                                     N'غرفة فردية (Single Room)',
                                     N'غرفة زوجية (Double Room)',
                                     N'جناح (Suite)'
                                 ))
                            THEN 1 ELSE 0 END;");
                if (ok != null && ok != DBNull.Value && Convert.ToInt32(ok) == 1)
                {
                    return;
                }
            }
            catch { }

            // Fix any legacy room types first
            try
            {
                ExecuteNonQuery(@"
                    UPDATE Rooms SET RoomType = N'غرفة فردية (Single Room)', PricePerNight = 80.00
                    WHERE RoomType NOT IN (
                        N'غرفة فردية (Single Room)',
                        N'غرفة زوجية (Double Room)',
                        N'جناح (Suite)'
                    ) AND RoomNumber % 100 <= 4;

                    UPDATE Rooms SET RoomType = N'غرفة زوجية (Double Room)', PricePerNight = 150.00
                    WHERE RoomType NOT IN (
                        N'غرفة فردية (Single Room)',
                        N'غرفة زوجية (Double Room)',
                        N'جناح (Suite)'
                    ) AND RoomNumber % 100 BETWEEN 5 AND 9;

                    UPDATE Rooms SET RoomType = N'جناح (Suite)', PricePerNight = 280.00
                    WHERE RoomType NOT IN (
                        N'غرفة فردية (Single Room)',
                        N'غرفة زوجية (Double Room)',
                        N'جناح (Suite)'
                    ) AND RoomNumber % 100 >= 10;");
            }
            catch { }

            // Delete any legacy rooms in floors >= 7 (rooms 700 to 899)
            try
            {
                ExecuteNonQuery("DELETE FROM Rooms WHERE RoomNumber >= 700;");
            }
            catch { }

            // Single bulk INSERT – inserts all 72 rooms at once using CROSS JOIN
            ExecuteNonQuery(@"
                INSERT INTO Rooms (RoomNumber, RoomType, PricePerNight, Status)
                SELECT
                    f.floor_n * 100 + r.room_n,
                    CASE
                        WHEN r.room_n <= 4 THEN N'غرفة فردية (Single Room)'
                        WHEN r.room_n <= 9 THEN N'غرفة زوجية (Double Room)'
                        ELSE N'جناح (Suite)'
                    END,
                    CASE
                        WHEN r.room_n <= 4 THEN 80.00
                        WHEN r.room_n <= 9 THEN 150.00
                        ELSE 280.00
                    END,
                    'Available'
                FROM
                    (VALUES (1),(2),(3),(4),(5),(6))        AS f(floor_n)
                    CROSS JOIN
                    (VALUES (1),(2),(3),(4),(5),(6),(7),(8),(9),(10),(11),(12)) AS r(room_n)
                WHERE NOT EXISTS (
                    SELECT 1 FROM Rooms
                    WHERE RoomNumber = f.floor_n * 100 + r.room_n
                );");
        }

        // Testing Mock Hooks
        public static Func<string, Dictionary<string, object>, DataTable> ExecuteQueryMock { get; set; }
        public static Func<string, Dictionary<string, object>, int> ExecuteNonQueryMock { get; set; }
        public static Func<string, Dictionary<string, object>, object> ExecuteScalarMock { get; set; }

        // ══════════════════════════════════════════════════════════════════
        //  Core Data Access Methods
        // ══════════════════════════════════════════════════════════════════

        /// <summary>Executes a SELECT and returns a DataTable.</summary>
        public static DataTable ExecuteQuery(string query, Dictionary<string, object> parameters = null)
        {
            if (ExecuteQueryMock != null) return ExecuteQueryMock(query, parameters);

            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.CommandTimeout = 30;
                    AddParameters(cmd, parameters);
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        /// <summary>Executes INSERT/UPDATE/DELETE and returns affected rows.</summary>
        public static int ExecuteNonQuery(string query, Dictionary<string, object> parameters = null)
        {
            if (ExecuteNonQueryMock != null) return ExecuteNonQueryMock(query, parameters);

            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.CommandTimeout = 30;
                    AddParameters(cmd, parameters);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>Executes a scalar query (e.g. COUNT or MAX).</summary>
        public static object ExecuteScalar(string query, Dictionary<string, object> parameters = null)
        {
            if (ExecuteScalarMock != null) return ExecuteScalarMock(query, parameters);

            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.CommandTimeout = 30;
                    AddParameters(cmd, parameters);
                    return cmd.ExecuteScalar();
                }
            }
        }

        // ── Private helpers ─────────────────────────────────────────────
        private static void AddParameters(SqlCommand cmd, Dictionary<string, object> parameters)
        {
            if (parameters == null) return;
            foreach (var kvp in parameters)
                cmd.Parameters.AddWithValue(kvp.Key, kvp.Value ?? DBNull.Value);
        }

        private static void ExecuteBatch(SqlConnection conn, string sql)
        {
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandTimeout = 60;
                cmd.ExecuteNonQuery();
            }
        }
    }
}
