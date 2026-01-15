using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaraStoreBUL.Security
{
    public static class AppSession
    {
        public static string AName { get; private set; } = "";
        public static string Role { get; private set; } = "";
        public static int StaffId { get; private set; }
        public static string StaffName { get; private set; } = "";
        public static string Position { get; private set; } = "";

        public static bool IsLoggedIn => !string.IsNullOrEmpty(AName);

        public static void Set(
            string aName,
            string role,
            int staffId,
            string staffName,
            string position)
        {
            AName = aName;
            Role = role;
            StaffId = staffId;
            StaffName = staffName;
            Position = position;
        }

        public static void Clear()
        {
            AName = "";
            Role = "";
            StaffId = 0;
            StaffName = "";
            Position = "";
        }
    }
}
