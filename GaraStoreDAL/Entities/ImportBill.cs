using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaraStoreDAL.Entities
{
    public class ImportBill
    {
        [Key]
        public int ImBillId { get; set; }

        public DateTime ImportDate { get; set; }
        public decimal TotalMoney { get; set; }

        [ForeignKey(nameof(Staff))]
        public int StaffId { get; set; }
        public Staff Staff { get; set; }

        public virtual ICollection<ImportBillDetail> ImportBillDetails { get; set; }
    }
}
