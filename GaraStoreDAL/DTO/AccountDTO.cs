using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaraStoreDAL.DTO
{
    public class AccountDTO
    {
        public string AName { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public int StaffId { get; set; }

        public string StaffName { get; set; } = string.Empty;

        public string Position { get; set; } = string.Empty;
    }
}
