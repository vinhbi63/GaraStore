using GaraStoreBUL.Interfaces;
using GaraStoreDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GaraStoreDAL.DAO;
using Microsoft.EntityFrameworkCore;
using GaraStoreDAL.DTO;

namespace GaraStoreBUL.Implements
{
    public class CarDAO : ICarDAO
    {
        private readonly GarageDbContext _db;

        public CarDAO(GarageDbContext db)
        {
            _db = db;
        }

        // =========================
        // GET ALL
        // =========================
        public List<CarDto> GetAll()
        {
            return _db.Cars
                .Include(c => c.Customer)
                .Select(c => new CarDto
                {
                    CarId = c.CarId,
                    LicensePlate = c.LicensePlate,
                    Brand = c.Brand,
                    Model = c.Model,
                    Year = c.Year,
                    CustomerId = c.CustomerId,
                    CustomerName = c.Customer != null ? c.Customer.FullName : ""
                })
                .ToList();
        }
        public List<CarDto> GetByCustomerId(int customerId)
        {
            return _db.Cars
                .Where(c => c.CustomerId == customerId)
                .Select(c => new CarDto
                {
                    CarId = c.CarId,
                    LicensePlate = c.LicensePlate,
                    Brand = c.Brand,
                    Model = c.Model,
                    Year = c.Year,
                    CustomerId = c.CustomerId,
                    CustomerName = c.Customer.FullName
                })
                .ToList();
        }

        // =========================
        // GET BY ID
        // =========================
        public CarDto? GetById(int id)
        {
            return _db.Cars
                .Where(c => c.CarId == id)
                .Select(c => new CarDto
                {
                    CarId = c.CarId,
                    LicensePlate = c.LicensePlate,
                    Brand = c.Brand,
                    Model = c.Model,
                    Year = c.Year,
                    CustomerId = c.CustomerId
                })
                .FirstOrDefault();
        }

        // =========================
        // ADD
        // =========================
        public void Add(CarDto dto)
        {
            _db.Cars.Add(new Car
            {
                CarId = dto.CarId,
                LicensePlate = dto.LicensePlate,
                Brand = dto.Brand,
                Model = dto.Model,
                Year = dto.Year,
                CustomerId = dto.CustomerId
            });

            _db.SaveChanges();
        }

        // =========================
        // UPDATE
        // =========================
        public void Update(CarDto dto)
        {
            var c = _db.Cars.First(x => x.CarId == dto.CarId);

            c.LicensePlate = dto.LicensePlate;
            c.Brand = dto.Brand ?? string.Empty;   // tránh null
            c.Model = dto.Model ?? string.Empty;
            c.Year = dto.Year;
            c.CustomerId = dto.CustomerId;

            _db.SaveChanges();
        }

        // =========================
        // DELETE
        // =========================
        public bool Delete(int id)
        {
            bool hasRepair = _db.RepairOrders.Any(r => r.CarId == id);
            if (hasRepair) return false;

            var c = _db.Cars.FirstOrDefault(x => x.CarId == id);
            if (c != null)
            {
                _db.Cars.Remove(c);
                _db.SaveChanges();
            }
            return true;
        }

        public int AddAndReturnId(CarDto dto)
        {
            var car = new Car
            {
                LicensePlate = dto.LicensePlate,
                Brand = dto.Brand,
                Model = dto.Model,
                Year = dto.Year,
                CustomerId = dto.CustomerId
            };

            _db.Cars.Add(car);
            _db.SaveChanges();

            return car.CarId; // 🔥 EF tự fill ID
        }
    }
}
