using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaraStoreDAL.DTO
{
    public class RepairOrderDetailHeaderDto
    {
        public int RepairOrderId { get; set; }
        public DateTime RepairDate { get; set; }

        public string CustomerName { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }

        public string LicensePlate { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }

        public string Description { get; set; }
        public decimal LaborCost { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
