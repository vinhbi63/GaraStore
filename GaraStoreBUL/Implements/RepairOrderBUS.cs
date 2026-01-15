using GaraStoreBUL.Interfaces;
using GaraStoreDAL.DAO;
using GaraStoreDAL.DAO.Interfaces;
using GaraStoreDAL.DTO;
using GaraStoreDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace GaraStoreBUL.Implements
{
    public class RepairOrderBUS : IRepairOrderBUS
    {
        private readonly GarageDbContext _db;
        private readonly IRepairOrderDAO _repairOrderDAO;
        private readonly IRepairOrderDAO _dao;

        public RepairOrderBUS(
            GarageDbContext db,
            GaraStoreDAL.DAO.Implements.CustomerDAO customerDAO,
            IRepairOrderDAO repairOrderDAO)
        {
            _db = db;
            _repairOrderDAO = repairOrderDAO;
        }


        public RepairOrderBUS(IRepairOrderDAO dao)
        {
            _dao = dao;
        }

        public void CreateRepairOrder(RepairOrderCreateDto dto)
        {
            using var transaction = _db.Database.BeginTransaction();

            try
            {
                // 1️⃣ Tạo phiếu sửa chữa
                var order = new RepairOrder
                {
                    CarId = dto.CarId,
                    RepairDate = dto.RepairDate,
                    Description = dto.Description,
                    LaborCost = dto.LaborCost,
                    Status = "Đang sửa"
                };

                _repairOrderDAO.Add(order);
                _db.SaveChanges(); // để có RepairOrderId

                // 2️⃣ Chi tiết sửa chữa + trừ kho
                foreach (var d in dto.Details)
                {
                    var part = _db.Parts.First(p => p.PartId == d.PartId);

                    if (part.StockQuantity < d.Quantity)
                        throw new Exception($"Phụ tùng {part.PartName} không đủ tồn kho");

                    // trừ kho
                    part.StockQuantity -= d.Quantity;

                    // thêm chi tiết
                    _db.RepairOrderDetails.Add(new RepairOrderDetail
                    {
                        RepairOrderId = order.RepairOrderId,
                        PartId = d.PartId,
                        Quantity = d.Quantity,
                        Price = d.UnitPrice
                    });
                }

                _db.SaveChanges();

                // 3️⃣ Commit
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public void CreateRepairOrderWithCustomerLookup(string v, CustomerDto customerInput, RepairOrderCreateDto orderDto)
        {
            throw new NotImplementedException();
        }
        public List<RepairOrderListDto> SearchByCustomerPhone(string phone)
        {
            phone ??= "";
            return _dao.GetByCustomerPhone(phone.Trim());
        }
        public RepairOrderDetailHeaderDto GetDetailHeader(int orderId)
        {
            return _dao.GetHeader(orderId);
        }

        public List<RepairOrderDetailLineDto> GetDetailLines(int orderId)
        {
            return _dao.GetDetails(orderId);
        }

    }
}
