using System;

namespace HotelManagementSystem
{
    public static class UserSession
    {
        public static string PassportNumber { get; set; } = string.Empty;
        public static string FullName { get; set; } = "ضيف";
        public static string Username { get; set; } = "guest";
        public static string Role { get; set; } = "Guest"; // "Admin", "Receptionist", "Maintenance"
        public static bool IsLoggedIn => !string.IsNullOrEmpty(PassportNumber) && PassportNumber != "PASS-GUEST";
    }
}
