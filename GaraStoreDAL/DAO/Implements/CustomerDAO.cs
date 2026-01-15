using GaraStoreDAL.DAO.Interfaces;
using GaraStoreDAL.DTO;
using GaraStoreDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaraStoreDAL.DAO.Implements
{
    public class CustomerDAO : ICustomerDAO
    {
        private readonly GarageDbContext _db;

        public CustomerDAO(GarageDbContext db)
        {
            _db = db;
        }

        // =========================
        // GET ALL
        // =========================
        public List<CustomerDto> GetAll()
        {
            return _db.Customers
                .Select(c => new CustomerDto
                {
                    CustomerId = c.CustomerId,
                    FullName = c.FullName,
                    Phone = c.Phone,
                    Address = c.Address,
                    Email = c.Email
                })
                .ToList();
        }

        // =========================
        // GET BY ID
        // =========================
        public CustomerDto? GetById(int id)
        {
            return _db.Customers
                .Where(c => c.CustomerId == id)
                .Select(c => new CustomerDto
                {
                    CustomerId = c.CustomerId,
                    FullName = c.FullName,
                    Phone = c.Phone,
                    Address = c.Address,
                    Email = c.Email
                })
                .FirstOrDefault();
        }

        // =========================
        // ADD
        // =========================
        public void Add(CustomerDto dto)
        {
            _db.Customers.Add(new Customer
            {
                FullName = dto.FullName,
                Phone = dto.Phone,
                Address = dto.Address,
                Email = dto.Email
            });

            _db.SaveChanges();
        }

        // =========================
        // UPDATE
        // =========================
        public void Update(CustomerDto dto)
        {
            var c = _db.Customers.First(x => x.CustomerId == dto.CustomerId);

            c.FullName = dto.FullName;
            c.Phone = dto.Phone ?? string.Empty;
            c.Address = dto.Address ?? string.Empty;
            c.Email = dto.Email ?? string.Empty;

            _db.SaveChanges();
        }

        // =========================
        // DELETE
        // =========================
        public bool Delete(int id)
        {
            bool hasCar = _db.Cars.Any(x => x.CustomerId == id);
            if (hasCar) return false;

            var c = _db.Customers.FirstOrDefault(x => x.CustomerId == id);
            if (c != null)
            {
                _db.Customers.Remove(c);
                _db.SaveChanges();
            }
            return true;
        }

        // =========================
        // GET BY PHONE (PHIẾU SỬA CHỮA)
        // =========================
        public CustomerDto? GetByPhone(string phone)
        {
            return _db.Customers
                .Where(c => c.Phone == phone)
                .Select(c => new CustomerDto
                {
                    CustomerId = c.CustomerId,
                    FullName = c.FullName,
                    Phone = c.Phone,
                    Address = c.Address,
                    Email = c.Email
                })
                .FirstOrDefault();
        }

        // =========================
        // ADD + RETURN ID (CHỈ DÙNG CHO PHIẾU SỬA CHỮA)
        // =========================
        public int AddAndReturnId(CustomerDto dto)
        {
            var entity = new Customer
            {
                FullName = dto.FullName,
                Phone = dto.Phone,
                Address = dto.Address,
                Email = dto.Email
            };

            _db.Customers.Add(entity);
            _db.SaveChanges();

            return entity.CustomerId;
        }
    }
}
