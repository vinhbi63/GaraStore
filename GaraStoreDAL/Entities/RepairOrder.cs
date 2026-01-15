using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaraStoreDAL.Entities
{
    public class RepairOrder
    {
        [Key]
        public int RepairOrderId { get; set; }

        public DateTime RepairDate { get; set; }

        [MaxLength(300)]
        public string Description { get; set; }

        public decimal LaborCost { get; set; }

        [MaxLength(50)]
        public string Status { get; set; }

        [ForeignKey(nameof(Car))]
        public int CarId { get; set; }
        public Car Car { get; set; }


        public virtual ICollection<RepairOrderDetail> RepairOrderDetails { get; set; }


    }
}
