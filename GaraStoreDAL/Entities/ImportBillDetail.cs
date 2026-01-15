using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaraStoreDAL.Entities
{
    public class ImportBillDetail
    {
        public int ImBillId { get; set; }
        public ImportBill ImportBill { get; set; }

        public int PartId { get; set; }
        public Part Part { get; set; }

        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
