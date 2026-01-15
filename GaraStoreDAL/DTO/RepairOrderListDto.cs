using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaraStoreDAL.DTO
{
    public class RepairOrderListDto
    {
        public int RepairOrderId { get; set; }
        public DateTime RepairDate { get; set; }
        public string CustomerName { get; set; }
        public string Phone { get; set; }
        public string LicensePlate { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
