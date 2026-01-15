using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaraStoreDAL.DTO
{
    public class PartDto
    {
        public int PartId { get; set; }
        public string PartName { get; set; } = "";
        public decimal UnitPrice { get; set; }
        public int StockQuantity { get; set; }
        public string Description { get; set; } = "";
    }
}
