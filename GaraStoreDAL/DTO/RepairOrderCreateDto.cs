using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaraStoreDAL.DTO
{
    public class RepairOrderCreateDto
    {
        public int CustomerId { get; set; }
        public int CarId { get; set; }

        public DateTime RepairDate { get; set; }
        public string Description { get; set; } = "";
        public decimal LaborCost { get; set; }

        public List<RepairOrderDetailDto> Details { get; set; } = new();
    }

    public class RepairOrderDetailDto
    {
        public int PartId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
