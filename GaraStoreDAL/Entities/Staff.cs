using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace GaraStoreDAL.Entities
{
    public class Staff
    {
        [Key]
        public int StaffId { get; set; }

        [Required, MaxLength(100)]
        public string FullName { get; set; }

        [MaxLength(20)]
        public string Phone { get; set; }

        [MaxLength(100)]
        public string Email { get; set; }

        [MaxLength(50)]
        public string Position { get; set; }

        public Account Account { get; set; }
        public virtual ICollection<ImportBill> ImportBills { get; set; }
    }
}
