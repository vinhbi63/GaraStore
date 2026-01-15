using GaraStoreBUL.Implements;
using GaraStoreDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GaraStoreDAL.DTO;
using GaraStoreDAL.DAO;

namespace GaraStoreBUL.Interfaces
{
    public interface ICarDAO
    {
        List<CarDto> GetAll();
        CarDto? GetById(int id);
        void Add(CarDto dto);
        void Update(CarDto dto);
        bool Delete(int id);
        List<CarDto> GetByCustomerId(int customerId);
        int AddAndReturnId(CarDto dto);
    }
}
