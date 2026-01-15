using GaraStoreDAL.DTO;
using GaraStoreDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaraStoreDAL.DAO.Interfaces
{
    public interface IRepairOrderDAO
    {
        void Add(RepairOrder order);
        List<RepairOrderListDto> GetByCustomerPhone(string phone);
        RepairOrderDetailHeaderDto GetHeader(int orderId);
        List<RepairOrderDetailLineDto> GetDetails(int orderId);
    }

}
