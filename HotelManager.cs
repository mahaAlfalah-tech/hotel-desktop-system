using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace HotelManagementSystem
{
    /// <summary>
    /// مدير الفندق - مع cache ذكي لمنع تكرار استعلامات قاعدة البيانات
    /// </summary>
    public class HotelManager
    {
        // ─── Cache لقائمة الغرف (30 ثانية صلاحية) ──────────────────────
        private List<Room> _roomsCache = null;
        private DateTime   _cacheTime  = DateTime.MinValue;
        private static readonly TimeSpan CacheExpiry = TimeSpan.FromSeconds(30);

        /// <summary>قائمة الغرف مع caching لمنع ضرب DB في كل استدعاء</summary>
        public List<Room> Rooms
        {
            get
            {
                if (_roomsCache == null || (DateTime.Now - _cacheTime) > CacheExpiry)
                    RefreshCache();
                return _roomsCache ?? new List<Room>();
            }
        }

        /// <summary>تحميل الغرف مباشرة من DB وتحديث الـ cache</summary>
        public void RefreshCache()
        {
            _roomsCache = LoadRoomsFromDb();
            _cacheTime  = DateTime.Now;
        }

        /// <summary>مسح الـ cache لإجبار إعادة القراءة</summary>
        public void InvalidateCache() => _roomsCache = null;

        private List<Room> LoadRoomsFromDb()
        {
            var list = new List<Room>();
            try
            {
                var dt = DatabaseHelper.ExecuteQuery(
                    "SELECT RoomNumber, RoomType, PricePerNight, Status FROM Rooms ORDER BY RoomNumber ASC");
                foreach (DataRow row in dt.Rows)
                {
                    RoomStatus stat = RoomStatus.Available;
                    Enum.TryParse(row["Status"].ToString(), out stat);
                    list.Add(new Room(
                        Convert.ToInt32(row["RoomNumber"]),
                        row["RoomType"].ToString(),
                        Convert.ToDouble(row["PricePerNight"]),
                        stat));
                }
            }
            catch { }
            return list;
        }

        // ─── طلبات الصيانة ────────────────────────────────────────────
        public List<MaintenanceRequest> MaintenanceRequests
        {
            get
            {
                var list = new List<MaintenanceRequest>();
                try
                {
                    var dt = DatabaseHelper.ExecuteQuery(
                        "SELECT * FROM MaintenanceRequests ORDER BY RequestTimestamp DESC");
                    int id = 1;
                    foreach (DataRow row in dt.Rows)
                    {
                        list.Add(new MaintenanceRequest(
                            id++,
                            row["RoomNumber"].ToString(),
                            row["IssueType"].ToString(),
                            row["Description"].ToString(),
                            row["Priority"].ToString(),
                            row["Status"].ToString(),
                            row["AssignedTechnicianPassport"].ToString(),
                            Convert.ToDateTime(row["RequestTimestamp"])));
                    }
                }
                catch { }
                return list;
            }
        }

        // ══════════════════════════════════════════════════════════════════
        //  إحصائيات — استعلام واحد GROUP BY بدل 4 استعلامات منفصلة
        // ══════════════════════════════════════════════════════════════════

        /// <summary>
        /// إرجاع إحصائيات حالات الغرف في استعلام واحد بدل 4 استعلامات
        /// </summary>
        public (int Available, int Occupied, int Maintenance, int Cleaning) GetRoomStats()
        {
            int avail = 0, occ = 0, maint = 0, clean = 0;
            try
            {
                var dt = DatabaseHelper.ExecuteQuery(
                    "SELECT Status, COUNT(*) AS Cnt FROM Rooms GROUP BY Status");
                foreach (DataRow row in dt.Rows)
                {
                    int cnt = Convert.ToInt32(row["Cnt"]);
                    switch (row["Status"].ToString())
                    {
                        case "Available":    avail = cnt; break;
                        case "Occupied":     occ   = cnt; break;
                        case "Maintenance":  maint = cnt; break;
                        case "NeedsCleaning":clean = cnt; break;
                    }
                }
            }
            catch { }
            return (avail, occ, maint, clean);
        }

        // الدوال الفردية – تعتمد على GetRoomStats للحفاظ على التوافق
        public int GetAvailableCount()    { try { return Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Rooms WHERE Status='Available'")); } catch { return 0; } }
        public int GetOccupiedCount()     { try { return Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Rooms WHERE Status='Occupied'")); } catch { return 0; } }
        public int GetMaintenanceCount()  { try { return Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Rooms WHERE Status='Maintenance'")); } catch { return 0; } }
        public int GetNeedsCleaningCount(){ try { return Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Rooms WHERE Status='NeedsCleaning'")); } catch { return 0; } }
        public int GetTotalCount()        { try { return Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Rooms")); } catch { return 0; } }

        /// <summary>فلترة الغرف حسب الحالة باستخدام الـ cache</summary>
        public List<Room> GetRoomsByStatus(RoomStatus status)
            => Rooms.Where(r => r.Status == status).ToList();

        /// <summary>الحصول على غرفة بواسطة رقمها من الـ cache</summary>
        public Room GetRoom(int roomNumber)
            => Rooms.FirstOrDefault(r => r.RoomNumber == roomNumber);

        // ══════════════════════════════════════════════════════════════════
        //  تحديث وحفظ في قاعدة البيانات
        // ══════════════════════════════════════════════════════════════════

        public bool UpdateRoom(int roomNumber, RoomStatus newStatus, double newPrice = -1)
        {
            try
            {
                if (newPrice >= 0)
                {
                    DatabaseHelper.ExecuteNonQuery(
                        "UPDATE Rooms SET Status=@status, PricePerNight=@price WHERE RoomNumber=@room",
                        new Dictionary<string, object>
                        {
                            {"@status", newStatus.ToString()},
                            {"@price",  newPrice},
                            {"@room",   roomNumber}
                        });
                }
                else
                {
                    DatabaseHelper.ExecuteNonQuery(
                        "UPDATE Rooms SET Status=@status WHERE RoomNumber=@room",
                        new Dictionary<string, object>
                        {
                            {"@status", newStatus.ToString()},
                            {"@room",   roomNumber}
                        });
                }
                InvalidateCache(); // مسح الـ cache بعد التحديث
                return true;
            }
            catch { return false; }
        }

        public bool CheckOutGuest(int roomNumber)
        {
            try
            {
                int rows = DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Rooms SET Status='NeedsCleaning' WHERE RoomNumber=@room AND Status='Occupied'",
                    new Dictionary<string, object> { {"@room", roomNumber} });
                if (rows > 0) InvalidateCache();
                return rows > 0;
            }
            catch { return false; }
        }

        // ══════════════════════════════════════════════════════════════════
        //  إدارة طلبات الصيانة
        // ══════════════════════════════════════════════════════════════════

        public void AddMaintenanceRequest(string roomNumber, string type, string desc, string prio)
        {
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO MaintenanceRequests " +
                    "(RoomNumber,RequestTimestamp,IssueType,Description,Priority,Status,AssignedTechnicianPassport) " +
                    "VALUES (@room,@ts,@type,@desc,@prio,N'جديد',N'')",
                    new Dictionary<string, object>
                    {
                        {"@room",  roomNumber},
                        {"@ts",    DateTime.Now},
                        {"@type",  type},
                        {"@desc",  desc},
                        {"@prio",  prio}
                    });
            }
            catch { }
        }

        public void UpdateRequestStatus(int id, string newStatus)
        {
            try
            {
                var req = MaintenanceRequests.FirstOrDefault(r => r.ID == id);
                if (req == null) return;
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE MaintenanceRequests SET Status=@status " +
                    "WHERE RoomNumber=@room AND RequestTimestamp=@ts",
                    new Dictionary<string, object>
                    {
                        {"@status", newStatus},
                        {"@room",   req.RoomNumber},
                        {"@ts",     req.RequestTimestamp}
                    });
            }
            catch { }
        }

        public void AssignRequestTechnician(int id, string techPassport)
        {
            try
            {
                var req = MaintenanceRequests.FirstOrDefault(r => r.ID == id);
                if (req == null) return;
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE MaintenanceRequests " +
                    "SET AssignedTechnicianPassport=@tech, " +
                    "    Status = CASE WHEN Status=N'جديد' THEN N'قيد التنفيذ' ELSE Status END " +
                    "WHERE RoomNumber=@room AND RequestTimestamp=@ts",
                    new Dictionary<string, object>
                    {
                        {"@tech", techPassport},
                        {"@room", req.RoomNumber},
                        {"@ts",   req.RequestTimestamp}
                    });
            }
            catch { }
        }
    }
}
