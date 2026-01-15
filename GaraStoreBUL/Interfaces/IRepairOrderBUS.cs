using GaraStoreDAL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaraStoreBUL.Interfaces
{
    public interface IRepairOrderBUS
    {
        void CreateRepairOrder(RepairOrderCreateDto dto);
        List<RepairOrderListDto> SearchByCustomerPhone(string phone);
        RepairOrderDetailHeaderDto GetDetailHeader(int orderId);
        List<RepairOrderDetailLineDto> GetDetailLines(int orderId);
    }
}
