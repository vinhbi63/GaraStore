using GaraStoreDAL.DTO;
using GaraStoreDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaraStoreBUL.Interfaces
{
    public interface ICarBUS
    {
        List<CarDto> LoadAll();
        CarDto? GetById(int id);

        void Add(CarDto dto);
        void Update(CarDto dto);
        bool Delete(int id); List<CarDto> LoadByCustomer(int customerId);

        void Commit(List<CarDto> cars, List<int> deletedIds);
        int CreateCar(CarDto dto);
    }
}
