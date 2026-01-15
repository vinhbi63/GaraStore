using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaraStoreDAL.Entities
{
    public class Account
    {
        [Key]
        [MaxLength(50)]
        public string AName { get; set; }

        [Required]
        public string Password { get; set; }

        [MaxLength(20)]
        public string Role { get; set; }

        [ForeignKey(nameof(Staff))]
        public int StaffId { get; set; }
        public Staff Staff { get; set; }
    }
}
