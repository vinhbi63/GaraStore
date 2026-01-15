using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaraStoreDAL.Entities
{
    public class Car
    {
        [Key]
        public int CarId { get; set; }

        [Required, MaxLength(20)]
        public string LicensePlate { get; set; }

        [MaxLength(50)]
        public string Brand { get; set; }

        [MaxLength(50)]
        public string Model { get; set; }

        public int Year { get; set; }

        [ForeignKey(nameof(Customer))]
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public virtual ICollection<RepairOrder> RepairOrders { get; set; }
    }
}
