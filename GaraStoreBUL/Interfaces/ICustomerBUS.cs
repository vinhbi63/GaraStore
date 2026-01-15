using GaraStoreDAL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaraStoreBUL.Interfaces
{
    public interface ICustomerBUS
    {
        List<CustomerDto> LoadAll();
        CustomerDto? GetById(int id);

        void Add(CustomerDto dto);
        void Update(CustomerDto dto);
        bool Delete(int id);

        void Commit(List<CustomerDto> customers, List<int> deletedIds);
    }
}
