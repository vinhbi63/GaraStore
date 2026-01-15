using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaraStoreDAL.Entities
{
    public class Part
    {
        [Key]
        public int PartId { get; set; }

        [Required, MaxLength(100)]
        public string PartName { get; set; }

        public decimal UnitPrice { get; set; }

        public int StockQuantity { get; set; }

        [MaxLength(200)]
        public string Description { get; set; }

        public virtual ICollection<RepairOrderDetail> RepairOrderDetails { get; set; }
        public virtual ICollection<ImportBillDetail> ImportBillDetails { get; set; }
    }
}
