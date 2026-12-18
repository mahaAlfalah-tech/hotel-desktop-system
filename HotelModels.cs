// TODO: change namespace to match your project
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace HotelManagementSystem
{
    public enum RoomStatus { Available, Occupied, Maintenance, NeedsCleaning, OutOfOrder }
    public enum RoomRelation { None, Married, Mahram }

    public class Room
    {
        public int RoomNumber { get; set; }
        public string RoomType { get; set; }
        public double PricePerNight { get; set; }
        public double Price { get { return PricePerNight; } set { PricePerNight = value; } }
        public RoomStatus Status { get; set; }
        public int Floor { get { return RoomNumber / 100; } }

        public Room()
        {
            RoomNumber = 0;
            RoomType = "غير محدد";
            PricePerNight = 0;
            Status = RoomStatus.Available;
        }

        public Room(int number, string type, double price, RoomStatus status)
        {
            RoomNumber = number; RoomType = type; PricePerNight = price; Status = status;
        }
    }

    public class Guest
    {
        private string _fullName = string.Empty;
        public string FullName 
        { 
            get 
            { 
                if (string.IsNullOrWhiteSpace(_fullName))
                {
                    string joined = $"{FirstName} {FatherName} {LastName}".Trim().Replace("  ", " ");
                    return string.IsNullOrEmpty(joined) ? "" : joined;
                }
                return _fullName;
            } 
            set 
            { 
                _fullName = value; 
                if (!string.IsNullOrEmpty(value))
                {
                    string[] parts = value.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length == 1)
                    {
                        FirstName = parts[0];
                        FatherName = string.Empty;
                        LastName = string.Empty;
                    }
                    else if (parts.Length == 2)
                    {
                        FirstName = parts[0];
                        FatherName = string.Empty;
                        LastName = parts[1];
                    }
                    else if (parts.Length >= 3)
                    {
                        FirstName = parts[0];
                        LastName = parts[parts.Length - 1];
                        FatherName = string.Join(" ", parts.Skip(1).Take(parts.Length - 2));
                    }
                }
            } 
        }

        public string FirstName { get; set; } = string.Empty;
        public string FatherName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string DocNumber { get; set; } = string.Empty;
    }

    public class BookedRoomSetup
    {
        public string RoomTypeName { get; set; } = string.Empty;
        public int RoomNumber { get; set; }
        public double PricePerNight { get; set; }
        public List<Guest> Guests { get; set; } = new List<Guest>();
        public RoomRelation Relation { get; set; } = RoomRelation.None;
        public string MarriageDocNumber { get; set; } = string.Empty;

        public bool HasMixedGenders
        {
            get
            {
                if (Guests.Count <= 1) return false;
                return Guests.Any(g => g.Gender == "ذكر") && Guests.Any(g => g.Gender == "أنثى");
            }
        }
    }

    public class HotelService
    {
        public int ID { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public string PriceType { get; set; } = "Flat";
    }

    public class ServiceItem
    {
        public int ServiceID { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public class BookingSession
    {
        public DateTime CheckIn { get; set; } = DateTime.Now;
        public DateTime CheckOut { get; set; } = DateTime.Now.AddDays(1);
        public int Nights { get { return (CheckOut - CheckIn).Days <= 0 ? 1 : (CheckOut - CheckIn).Days; } }
        public int RoomsCount { get; set; } = 1;
        public List<BookedRoomSetup> Rooms { get; set; } = new List<BookedRoomSetup>();
        public Dictionary<string, bool> SelectedServices { get; set; } = new Dictionary<string, bool>();
        public int TotalGuests { get { return Rooms.Sum(r => r.Guests.Count); } }
        public decimal RoomsCost { get { return (decimal)Rooms.Sum(r => r.PricePerNight * Nights); } }
        public decimal TotalAmount { get; set; }
        public string SelectedMealPlan { get; set; } = "[إقامة فقط - Room Only]";
        public decimal MealPlanPricePerPersonPerNight { get; set; } = 0.00m;
    }

    public class BookingResult
    {
        public string BookingRef { get; set; } = string.Empty;
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; } = "حجز مؤكد";
        public List<BookedRoomSetup> Rooms { get; set; } = new List<BookedRoomSetup>();
        public List<string> SelectedServiceNames { get; set; } = new List<string>();
        public int Nights { get { return (CheckOut - CheckIn).Days <= 0 ? 1 : (CheckOut - CheckIn).Days; } }

        public string MealPlan { get; set; } = "[إقامة فقط - Room Only]";
        public string SelectedServices { get; set; } = string.Empty;
        public string CreatedByPassportNumber { get; set; } = string.Empty;
        public DateTime? ActualCheckIn { get; set; }
        public DateTime? ActualCheckOut { get; set; }
    }

    public static class BookingHistory
    {
        public static List<BookingResult> All
        {
            get { return LoadAllBookings(); }
        }

        public static string NextRef()
        {
            try
            {
                object maxVal = DatabaseHelper.ExecuteScalar("SELECT MAX(BookingRef) FROM Bookings");
                if (maxVal != null && maxVal != DBNull.Value)
                {
                    string lastRef = maxVal.ToString();
                    string[] parts = lastRef.Split('-');
                    if (parts.Length == 3 && int.TryParse(parts[2], out int lastNum))
                    {
                        return "BK-" + DateTime.Now.Year + "-" + (lastNum + 1);
                    }
                }
            }
            catch { }
            return "BK-" + DateTime.Now.Year + "-1001";
        }

        private static List<BookingResult> LoadAllBookings()
        {
            var list = new List<BookingResult>();
            try
            {
                // Single query for all bookings
                var dtBookings = DatabaseHelper.ExecuteQuery(
                    "SELECT * FROM Bookings ORDER BY BookingTimestamp DESC");

                if (dtBookings.Rows.Count == 0) return list;

                // Pre-load ALL guests in ONE query (join with rooms to get room info)
                var dtAllGuests = DatabaseHelper.ExecuteQuery(@"
                    SELECT bg.BookingRef, bg.RoomNumber, bg.GuestPassportNumber,
                           bg.FullName, bg.PhoneNumber, bg.Gender,
                           bg.Relation, bg.MarriageDocNumber,
                           bg.FirstName, bg.FatherName, bg.LastName,
                           ISNULL(r.RoomType, N'غرفة فردية (Single Room)') AS RoomType,
                           ISNULL(r.PricePerNight, 100.0) AS PricePerNight
                    FROM BookingGuests bg
                    LEFT JOIN Rooms r ON r.RoomNumber = bg.RoomNumber");

                // Index guests by BookingRef -> RoomNumber
                var guestIndex = new Dictionary<string,
                    Dictionary<int, (List<Guest> Guests, string Relation, string DocNum,
                                     string RoomType, double Price)>>();

                foreach (DataRow gr in dtAllGuests.Rows)
                {
                    string bRef  = gr["BookingRef"].ToString();
                    int    roomNo = Convert.ToInt32(gr["RoomNumber"]);

                    if (!guestIndex.ContainsKey(bRef))
                        guestIndex[bRef] = new Dictionary<int, (List<Guest>, string, string, string, double)>();

                    if (!guestIndex[bRef].ContainsKey(roomNo))
                        guestIndex[bRef][roomNo] = (
                            new List<Guest>(),
                            gr["Relation"]?.ToString() ?? "None",
                            gr["MarriageDocNumber"]?.ToString() ?? "",
                            gr["RoomType"].ToString(),
                            Convert.ToDouble(gr["PricePerNight"]));

                    var guest = new Guest
                    {
                        FullName    = gr["FullName"].ToString(),
                        PhoneNumber = gr["PhoneNumber"]?.ToString() ?? "",
                        Gender      = gr["Gender"].ToString(),
                        DocNumber   = gr["GuestPassportNumber"]?.ToString() ?? ""
                    };
                    if (gr.Table.Columns.Contains("FirstName") && gr["FirstName"] != DBNull.Value)
                        guest.FirstName = gr["FirstName"].ToString();
                    if (gr.Table.Columns.Contains("FatherName") && gr["FatherName"] != DBNull.Value)
                        guest.FatherName = gr["FatherName"].ToString();
                    if (gr.Table.Columns.Contains("LastName") && gr["LastName"] != DBNull.Value)
                        guest.LastName = gr["LastName"].ToString();

                    guestIndex[bRef][roomNo].Guests.Add(guest);
                }

                // Build BookingResult objects from the pre-loaded data
                foreach (DataRow row in dtBookings.Rows)
                {
                    string refCode  = row["BookingRef"].ToString();
                    string mealPlan = row["MealPlan"] != DBNull.Value
                        ? row["MealPlan"].ToString() : "[إقامة فقط - Room Only]";
                    string selectedServices = row["SelectedServices"] != DBNull.Value
                        ? row["SelectedServices"].ToString() : "";

                    var booking = new BookingResult
                    {
                        BookingRef  = refCode,
                        CheckIn     = Convert.ToDateTime(row["CheckIn"]),
                        CheckOut    = Convert.ToDateTime(row["CheckOut"]),
                        TotalAmount = Convert.ToDecimal(row["TotalAmount"]),
                        Status      = row["Status"].ToString(),
                        CreatedAt   = Convert.ToDateTime(row["BookingTimestamp"]),
                        Rooms       = new List<BookedRoomSetup>(),
                        MealPlan    = mealPlan,
                        SelectedServices = selectedServices,
                        SelectedServiceNames = string.IsNullOrEmpty(selectedServices)
                            ? new List<string> { "باقة وجبات الطعام" + mealPlan }
                            : selectedServices.Split(',').ToList(),
                        CreatedByPassportNumber = row.Table.Columns.Contains("CreatedByPassportNumber")
                            && row["CreatedByPassportNumber"] != DBNull.Value
                            ? row["CreatedByPassportNumber"].ToString() : string.Empty,
                        ActualCheckIn = row.Table.Columns.Contains("ActualCheckIn") && row["ActualCheckIn"] != DBNull.Value ? Convert.ToDateTime(row["ActualCheckIn"]) : (DateTime?)null,
                        ActualCheckOut = row.Table.Columns.Contains("ActualCheckOut") && row["ActualCheckOut"] != DBNull.Value ? Convert.ToDateTime(row["ActualCheckOut"]) : (DateTime?)null
                    };

                    // Attach rooms & guests from pre-loaded index
                    if (guestIndex.ContainsKey(refCode))
                    {
                        foreach (var kvp in guestIndex[refCode])
                        {
                            int roomNo = kvp.Key;
                            var info   = kvp.Value;
                            RoomRelation rel = RoomRelation.None;
                            Enum.TryParse(info.Relation, out rel);

                            booking.Rooms.Add(new BookedRoomSetup
                            {
                                RoomNumber        = roomNo,
                                RoomTypeName      = info.RoomType,
                                PricePerNight     = info.Price,
                                Guests            = info.Guests,
                                Relation          = rel,
                                MarriageDocNumber = info.DocNum
                            });
                        }
                    }

                    list.Add(booking);
                }
            }
            catch { }
            return list;
        }

        public static void Add(BookingResult b)
        {
            using (var conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        // 0. Ensure the Main Guest exists in the Guests table first (to satisfy the FK constraint)
                        var primaryGuest = b.Rooms.First().Guests.First();
                        string checkGuestQuery = "SELECT COUNT(*) FROM Guests WHERE PassportNumber = @pass";
                        int mainGuestExists = 0;
                        using (var cmd = new SqlCommand(checkGuestQuery, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@pass", primaryGuest.DocNumber);
                            mainGuestExists = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        if (mainGuestExists == 0)
                        {
                            string insertGuestQuery = "INSERT INTO Guests (PassportNumber, FullName, Gender, Phone, FirstName, FatherName, LastName) VALUES (@pass, @name, @gender, @phone, @firstName, @fatherName, @lastName)";
                            using (var cmd = new SqlCommand(insertGuestQuery, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@pass", primaryGuest.DocNumber);
                                cmd.Parameters.AddWithValue("@name", primaryGuest.FullName);
                                cmd.Parameters.AddWithValue("@gender", primaryGuest.Gender);
                                cmd.Parameters.AddWithValue("@phone", string.IsNullOrEmpty(primaryGuest.PhoneNumber) ? "0910000000" : primaryGuest.PhoneNumber);
                                cmd.Parameters.AddWithValue("@firstName", primaryGuest.FirstName ?? string.Empty);
                                cmd.Parameters.AddWithValue("@fatherName", primaryGuest.FatherName ?? string.Empty);
                                cmd.Parameters.AddWithValue("@lastName", primaryGuest.LastName ?? string.Empty);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            string updateGuestQuery = "UPDATE Guests SET FullName = @name, Gender = @gender, Phone = @phone, FirstName = @firstName, FatherName = @fatherName, LastName = @lastName WHERE PassportNumber = @pass";
                            using (var cmd = new SqlCommand(updateGuestQuery, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@pass", primaryGuest.DocNumber);
                                cmd.Parameters.AddWithValue("@name", primaryGuest.FullName);
                                cmd.Parameters.AddWithValue("@gender", primaryGuest.Gender);
                                cmd.Parameters.AddWithValue("@phone", string.IsNullOrEmpty(primaryGuest.PhoneNumber) ? "0910000000" : primaryGuest.PhoneNumber);
                                cmd.Parameters.AddWithValue("@firstName", primaryGuest.FirstName ?? string.Empty);
                                cmd.Parameters.AddWithValue("@fatherName", primaryGuest.FatherName ?? string.Empty);
                                cmd.Parameters.AddWithValue("@lastName", primaryGuest.LastName ?? string.Empty);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // 1. Insert Booking Record
                        // Verify that the meal plan exists in Packages to prevent FK constraint violations
                        string verifiedMealPlan = b.MealPlan;
                        string checkMealPlanQuery = "SELECT COUNT(*) FROM Packages WHERE PackageName = @meal";
                        int mealPlanExists = 0;
                        using (var cmd = new SqlCommand(checkMealPlanQuery, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@meal", verifiedMealPlan);
                            mealPlanExists = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        if (mealPlanExists == 0)
                        {
                            // Try to get first available package from database as a safe fallback
                            string getFallbackMealQuery = "SELECT TOP 1 PackageName FROM Packages";
                            using (var cmd = new SqlCommand(getFallbackMealQuery, conn, trans))
                            {
                                object fallback = cmd.ExecuteScalar();
                                if (fallback != null && fallback != DBNull.Value)
                                {
                                    verifiedMealPlan = fallback.ToString();
                                }
                                else
                                {
                                    verifiedMealPlan = "[إقامة فقط - Room Only]";
                                }
                            }
                        }

                        string insBooking = "INSERT INTO Bookings (GuestPassport, BookingTimestamp, BookingRef, CheckIn, CheckOut, TotalAmount, Status, MealPlan, SelectedServices, CreatedByPassportNumber) " +
                                            "VALUES (@guestPass, @timestamp, @ref, @checkin, @checkout, @amount, @status, @meal, @services, @createdby)";
                        using (var cmd = new SqlCommand(insBooking, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@guestPass", b.Rooms.First().Guests.First().DocNumber);
                            cmd.Parameters.AddWithValue("@timestamp", b.CreatedAt);
                            cmd.Parameters.AddWithValue("@ref", b.BookingRef);
                            cmd.Parameters.AddWithValue("@checkin", b.CheckIn);
                            cmd.Parameters.AddWithValue("@checkout", b.CheckOut);
                            cmd.Parameters.AddWithValue("@amount", b.TotalAmount);
                            cmd.Parameters.AddWithValue("@status", b.Status);
                            cmd.Parameters.AddWithValue("@meal", verifiedMealPlan);
                            cmd.Parameters.AddWithValue("@services", b.SelectedServices);
                            cmd.Parameters.AddWithValue("@createdby", b.CreatedByPassportNumber);
                            cmd.ExecuteNonQuery();
                        }

                        // 2. Insert Guests, Companions, BookingGuests, and Auto-Update Rooms Status to 'Occupied'
                        for (int rIdx = 0; rIdx < b.Rooms.Count; rIdx++)
                        {
                            var bookedRoom = b.Rooms[rIdx];
                            for (int j = 0; j < bookedRoom.Guests.Count; j++)
                            {
                                var guest = bookedRoom.Guests[j];
                                string insGuest = "INSERT INTO BookingGuests (GuestPassport, BookingTimestamp, RoomNumber, GuestPassportNumber, FullName, PhoneNumber, Gender, Relation, MarriageDocNumber, BookingRef, FirstName, FatherName, LastName) " +
                                                   "VALUES (@bookingGuestPass, @timestamp, @room, @guestPassNo, @name, @phone, @gender, @relation, @mDoc, @ref, @firstName, @fatherName, @lastName)";
                                using (var cmd = new SqlCommand(insGuest, conn, trans))
                                {
                                    cmd.Parameters.AddWithValue("@bookingGuestPass", b.Rooms.First().Guests.First().DocNumber);
                                    cmd.Parameters.AddWithValue("@timestamp", b.CreatedAt);
                                    cmd.Parameters.AddWithValue("@room", bookedRoom.RoomNumber);
                                    cmd.Parameters.AddWithValue("@guestPassNo", guest.DocNumber);
                                    cmd.Parameters.AddWithValue("@name", guest.FullName);
                                    cmd.Parameters.AddWithValue("@phone", string.IsNullOrEmpty(guest.PhoneNumber) ? "0910000000" : guest.PhoneNumber);
                                    cmd.Parameters.AddWithValue("@gender", guest.Gender);
                                    cmd.Parameters.AddWithValue("@relation", bookedRoom.Relation.ToString());
                                    cmd.Parameters.AddWithValue("@mDoc", bookedRoom.MarriageDocNumber);
                                    cmd.Parameters.AddWithValue("@ref", b.BookingRef);
                                    cmd.Parameters.AddWithValue("@firstName", guest.FirstName ?? string.Empty);
                                    cmd.Parameters.AddWithValue("@fatherName", guest.FatherName ?? string.Empty);
                                    cmd.Parameters.AddWithValue("@lastName", guest.LastName ?? string.Empty);
                                    cmd.ExecuteNonQuery();
                                }

                                if (rIdx == 0 && j == 0) // Main Guest (Primary Booker) of the entire booking
                                {
                                    string checkQuery = "SELECT COUNT(*) FROM Guests WHERE PassportNumber = @pass";
                                    int guestExists = 0;
                                    using (var cmd = new SqlCommand(checkQuery, conn, trans))
                                    {
                                        cmd.Parameters.AddWithValue("@pass", guest.DocNumber);
                                        guestExists = Convert.ToInt32(cmd.ExecuteScalar());
                                    }

                                    if (guestExists == 0)
                                    {
                                        string insertQuery = "INSERT INTO Guests (PassportNumber, FullName, Gender, Phone, FirstName, FatherName, LastName) VALUES (@pass, @name, @gender, @phone, @firstName, @fatherName, @lastName)";
                                        using (var cmd = new SqlCommand(insertQuery, conn, trans))
                                        {
                                            cmd.Parameters.AddWithValue("@pass", guest.DocNumber);
                                            cmd.Parameters.AddWithValue("@name", guest.FullName);
                                            cmd.Parameters.AddWithValue("@gender", guest.Gender);
                                            cmd.Parameters.AddWithValue("@phone", string.IsNullOrEmpty(guest.PhoneNumber) ? "0910000000" : guest.PhoneNumber);
                                            cmd.Parameters.AddWithValue("@firstName", guest.FirstName ?? string.Empty);
                                            cmd.Parameters.AddWithValue("@fatherName", guest.FatherName ?? string.Empty);
                                            cmd.Parameters.AddWithValue("@lastName", guest.LastName ?? string.Empty);
                                            cmd.ExecuteNonQuery();
                                        }
                                    }
                                    else
                                    {
                                        string updateQuery = "UPDATE Guests SET FullName = @name, Gender = @gender, Phone = @phone, FirstName = @firstName, FatherName = @fatherName, LastName = @lastName WHERE PassportNumber = @pass";
                                        using (var cmd = new SqlCommand(updateQuery, conn, trans))
                                        {
                                            cmd.Parameters.AddWithValue("@pass", guest.DocNumber);
                                            cmd.Parameters.AddWithValue("@name", guest.FullName);
                                            cmd.Parameters.AddWithValue("@gender", guest.Gender);
                                            cmd.Parameters.AddWithValue("@phone", string.IsNullOrEmpty(guest.PhoneNumber) ? "0910000000" : guest.PhoneNumber);
                                            cmd.Parameters.AddWithValue("@firstName", guest.FirstName ?? string.Empty);
                                            cmd.Parameters.AddWithValue("@fatherName", guest.FatherName ?? string.Empty);
                                            cmd.Parameters.AddWithValue("@lastName", guest.LastName ?? string.Empty);
                                            cmd.ExecuteNonQuery();
                                        }
                                    }
                                }
                                else // Companion (index > 0 or extra rooms)
                                {
                                    string checkQuery = "SELECT COUNT(*) FROM Companions WHERE CompanionPassport = @pass";
                                    int companionExists = 0;
                                    using (var cmd = new SqlCommand(checkQuery, conn, trans))
                                    {
                                        cmd.Parameters.AddWithValue("@pass", guest.DocNumber);
                                        companionExists = Convert.ToInt32(cmd.ExecuteScalar());
                                    }

                                    if (companionExists == 0)
                                    {
                                        string insertQuery = "INSERT INTO Companions (CompanionPassport, GuestPassport, BookingTimestamp, FullName, Gender, FirstName, FatherName, LastName) VALUES (@pass, @guestPass, @timestamp, @name, @gender, @firstName, @fatherName, @lastName)";
                                        using (var cmd = new SqlCommand(insertQuery, conn, trans))
                                        {
                                            cmd.Parameters.AddWithValue("@pass", guest.DocNumber);
                                            cmd.Parameters.AddWithValue("@guestPass", b.Rooms.First().Guests.First().DocNumber);
                                            cmd.Parameters.AddWithValue("@timestamp", b.CreatedAt);
                                            cmd.Parameters.AddWithValue("@name", guest.FullName);
                                            cmd.Parameters.AddWithValue("@gender", guest.Gender);
                                            cmd.Parameters.AddWithValue("@firstName", guest.FirstName ?? string.Empty);
                                            cmd.Parameters.AddWithValue("@fatherName", guest.FatherName ?? string.Empty);
                                            cmd.Parameters.AddWithValue("@lastName", guest.LastName ?? string.Empty);
                                            cmd.ExecuteNonQuery();
                                        }
                                    }
                                    else
                                    {
                                        string updateQuery = "UPDATE Companions SET GuestPassport = @guestPass, BookingTimestamp = @timestamp, FullName = @name, Gender = @gender, FirstName = @firstName, FatherName = @fatherName, LastName = @lastName WHERE CompanionPassport = @pass";
                                        using (var cmd = new SqlCommand(updateQuery, conn, trans))
                                        {
                                            cmd.Parameters.AddWithValue("@pass", guest.DocNumber);
                                            cmd.Parameters.AddWithValue("@guestPass", b.Rooms.First().Guests.First().DocNumber);
                                            cmd.Parameters.AddWithValue("@timestamp", b.CreatedAt);
                                            cmd.Parameters.AddWithValue("@name", guest.FullName);
                                            cmd.Parameters.AddWithValue("@gender", guest.Gender);
                                            cmd.Parameters.AddWithValue("@firstName", guest.FirstName ?? string.Empty);
                                            cmd.Parameters.AddWithValue("@fatherName", guest.FatherName ?? string.Empty);
                                            cmd.Parameters.AddWithValue("@lastName", guest.LastName ?? string.Empty);
                                            cmd.ExecuteNonQuery();
                                        }
                                    }
                                }
                            }

                            // Automate UPDATE Room status to 'Occupied'
                            string updateRoom = "UPDATE Rooms SET Status = 'Occupied' WHERE RoomNumber = @room";
                            using (var cmd = new SqlCommand(updateRoom, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@room", bookedRoom.RoomNumber);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // 3. Log this action to EmployeeLog (سجل الحركات الأمنية)
                        try
                        {
                            string empName = "موظف الاستقبال";
                            string getEmpNameQuery = "SELECT FullName FROM Users WHERE PassportNumber = @pNo";
                            using (var cmd = new SqlCommand(getEmpNameQuery, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@pNo", string.IsNullOrEmpty(b.CreatedByPassportNumber) ? "PASS-SYSTEM" : b.CreatedByPassportNumber);
                                object nameObj = cmd.ExecuteScalar();
                                if (nameObj != null && nameObj != DBNull.Value)
                                {
                                    empName = nameObj.ToString();
                                }
                            }

                            string logQuery = "INSERT INTO EmployeeLog (EmployeePassport, LogTimestamp, ActionName, EmployeeName, TableName, ActionDetails) " +
                                               "VALUES (@empPass, SYSUTCDATETIME(), N'تسجيل حجز جديد', @empName, 'Bookings', @details)";
                            using (var cmd = new SqlCommand(logQuery, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@empPass", string.IsNullOrEmpty(b.CreatedByPassportNumber) ? "PASS-RECEP-111" : b.CreatedByPassportNumber);
                                cmd.Parameters.AddWithValue("@empName", empName);
                                cmd.Parameters.AddWithValue("@details", $"تم تسجيل حجز فندقي جديد برقم المرجع: {b.BookingRef} للنزيل الرئيسي: {primaryGuest.FullName} بقيمة إجمالية: {b.TotalAmount:N2} د.ل");
                                cmd.ExecuteNonQuery();
                            }
                        }
                        catch { }

                        trans.Commit();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        System.Diagnostics.Debug.WriteLine("Error saving booking (Transaction Rolled Back)" + ex.Message);
                        throw;
                    }
                }
            }
        }
    }

    public static class HotelData
    {
        public static List<Room> RoomsList
        {
            get
            {
                var list = new List<Room>();
                try
                {
                    var dt = DatabaseHelper.ExecuteQuery("SELECT * FROM Rooms");
                    foreach (System.Data.DataRow row in dt.Rows)
                    {
                        string statStr = row["Status"].ToString();
                        RoomStatus stat = RoomStatus.Available;
                        Enum.TryParse(statStr, out stat);
                        list.Add(new Room(
                            Convert.ToInt32(row["RoomNumber"]),
                            row["RoomType"].ToString(),
                            Convert.ToDouble(row["PricePerNight"]),
                            stat
                        ));
                    }
                }
                catch {}
                return list;
            }
        }

        public static List<HotelService> ServicesList { get; set; } = new List<HotelService>();

        static HotelData()
        {
            ServicesList.Add(new HotelService { ID = 1, ServiceName = "باقة الإقامة الأساسية (غرفة فقط بدون وجبات)", UnitPrice = 0, PriceType = "Flat" });
            ServicesList.Add(new HotelService { ID = 2, ServiceName = "باقة نصف إقامة (تشمل وجبتي الإفطار والعشاء اليومي)", UnitPrice = 45, PriceType = "PerPersonPerNight" });
            ServicesList.Add(new HotelService { ID = 3, ServiceName = "باقة الإقامة الكاملة السوبر (تشمل جميع الوجبات والمشروبات المفتوحة)", UnitPrice = 90, PriceType = "PerPersonPerNight" });
        }
    }

    public class MaintenanceRequest
    {
        public int ID { get; set; } // Temporary runtime ID for DataGridView binding
        public string RoomNumber { get; set; }
        public string Location { get { return RoomNumber; } set { RoomNumber = value; } }
        public string IssueType { get; set; }
        public string Description { get; set; }
        public string Priority { get; set; }
        public string Status { get; set; }
        public string AssignedTechnicianPassport { get; set; }
        public DateTime RequestTimestamp { get; set; }
        
        // Wrapper properties for UI/backward compatibility
        public string AssignedTo { get { return AssignedTechnicianPassport; } set { AssignedTechnicianPassport = value; } }
        public DateTime CreatedAt { get { return RequestTimestamp; } set { RequestTimestamp = value; } }

        public MaintenanceRequest(int id, string roomNo, string type, string desc, string prio, string status, string assignedTechPassport, DateTime timestamp)
        {
            ID = id;
            RoomNumber = roomNo;
            IssueType = type;
            Description = desc;
            Priority = prio;
            Status = status;
            AssignedTechnicianPassport = assignedTechPassport;
            RequestTimestamp = timestamp;
        }
    }

    public class Technician
    {
        // New schema properties
        public string TechnicianPassport { get; set; } = string.Empty;
        public string TechnicianName { get; set; } = string.Empty;
        public string TechnicianPhone { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;

        // Old properties kept for backward compatibility and compilation safety
        public int TechnicianID { get; set; }
        public string FullName { get { return TechnicianName; } set { TechnicianName = value; } }
        public string Specialty { get { return Specialization; } set { Specialization = value; } }
        public string TechnicianType { get; set; } = "Internal";
        public decimal MonthlySalary { get; set; } = 0.00m;
        public decimal HourlyRate { get; set; } = 0.00m;
        public decimal FixedVisitRate { get; set; } = 0.00m;
        public bool IsAvailable { get; set; } = true;

        public string DisplayName { get { return $"{TechnicianName} ({TechnicianPassport})"; } }
    }
}
