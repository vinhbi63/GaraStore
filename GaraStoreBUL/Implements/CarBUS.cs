using GaraStoreBUL.Interfaces;
using GaraStoreDAL.DTO;
using GaraStoreDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace GaraStoreBUL.Implements
{
    public class CarBUS : ICarBUS
    {
        private readonly ICarDAO _carDAO;

        public CarBUS(ICarDAO carDAO)
        {
            _carDAO = carDAO;
        }

        // =========================
        // LOAD ALL
        // =========================
        public List<CarDto> LoadAll()
        {
            return _carDAO.GetAll();
        }

        // =========================
        // GET BY ID
        // =========================
        public CarDto? GetById(int id)
        {
            if (id <= 0) return null;
            return _carDAO.GetById(id);
        }

        // =========================
        // ADD
        // =========================
        public void Add(CarDto dto)
        {
            _carDAO.Add(dto);
        }

        // =========================
        // UPDATE
        // =========================
        public void Update(CarDto dto)
        {
            _carDAO.Update(dto);
        }

        // =========================
        // DELETE
        // =========================
        public bool Delete(int id)
        {
            return _carDAO.Delete(id);
        }

        // =========================
        // COMMIT (GIỐNG BOOKBUS)
        // =========================
        public void Commit(List<CarDto> cars, List<int> deletedIds)
        {
            // 1. XÓA
            foreach (var id in deletedIds.Distinct())
            {
                _carDAO.Delete(id);
            }

            // 2. ADD / UPDATE
            foreach (var c in cars)
            {
                if (c.CarId == 0)
                {
                    _carDAO.Add(c);
                }
                else
                {
                    _carDAO.Update(c);
                }
            }

        }
        public List<CarDto> LoadByCustomer(int customerId)
        {
            return _carDAO.GetByCustomerId(customerId);
        }
        public int CreateCar(CarDto dto)
        {
            return _carDAO.AddAndReturnId(dto);
        }

    }
}