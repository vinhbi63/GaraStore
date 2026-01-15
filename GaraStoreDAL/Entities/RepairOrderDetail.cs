using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaraStoreDAL.Entities
{
    public class RepairOrderDetail
    {
        public int RepairOrderId { get; set; }
        public RepairOrder RepairOrder { get; set; }

        public int PartId { get; set; }
        public Part Part { get; set; }

        public int Quantity { get; set; }
        public decimal Price { get; set; }


    }
}
