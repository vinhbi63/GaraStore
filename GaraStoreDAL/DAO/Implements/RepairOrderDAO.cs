using GaraStoreDAL.DAO.Interfaces;
using GaraStoreDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GaraStoreDAL.DTO;


namespace GaraStoreDAL.DAO.Implements
{
    public class RepairOrderDAO : IRepairOrderDAO
    {
        private readonly GarageDbContext _db;
        public RepairOrderDAO(GarageDbContext db) => _db = db;

        public void Add(RepairOrder order)
        {
            _db.RepairOrders.Add(order);
        }
        public List<RepairOrderListDto> GetByCustomerPhone(string phone)
        {
            phone ??= "";

            return _db.RepairOrders
                .Where(ro => ro.Car.Customer.Phone.StartsWith(phone))
                .Select(ro => new RepairOrderListDto
                {
                    RepairOrderId = ro.RepairOrderId,
                    RepairDate = ro.RepairDate,
                    CustomerName = ro.Car.Customer.FullName,
                    Phone = ro.Car.Customer.Phone,
                    LicensePlate = ro.Car.LicensePlate,
                    TotalAmount =
                        ro.LaborCost +
                        ro.RepairOrderDetails.Sum(d => d.Quantity * d.Price)
                })
                .OrderByDescending(x => x.RepairDate)
                .ToList();
        }
        public RepairOrderDetailHeaderDto GetHeader(int orderId)
        {
            return _db.RepairOrders
                .Where(ro => ro.RepairOrderId == orderId)
                .Select(ro => new RepairOrderDetailHeaderDto
                {
                    RepairOrderId = ro.RepairOrderId,
                    RepairDate = ro.RepairDate,

                    CustomerName = ro.Car.Customer.FullName,
                    Phone = ro.Car.Customer.Phone,
                    Address = ro.Car.Customer.Address,

                    LicensePlate = ro.Car.LicensePlate,
                    Brand = ro.Car.Brand,
                    Model = ro.Car.Model,
                    Year = ro.Car.Year,

                    Description = ro.Description,
                    LaborCost = ro.LaborCost,

                    TotalAmount =
                        ro.LaborCost +
                        ro.RepairOrderDetails.Sum(d => d.Quantity * d.Price)
                })
                .FirstOrDefault();
        }
        public List<RepairOrderDetailLineDto> GetDetails(int orderId)
        {
            return _db.RepairOrderDetails
                .Where(d => d.RepairOrderId == orderId)
                .Select(d => new RepairOrderDetailLineDto
                {
                    PartName = d.Part.PartName,
                    Quantity = d.Quantity,
                    Price = d.Price
                })
                .ToList();
        }

    }

}

