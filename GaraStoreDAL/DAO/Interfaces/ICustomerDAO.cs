using GaraStoreDAL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaraStoreDAL.DAO.Interfaces
{
    public interface ICustomerDAO
    {
        List<CustomerDto> GetAll();
        CustomerDto? GetById(int id);

        void Add(CustomerDto dto);
        void Update(CustomerDto dto);
        bool Delete(int id);
        CustomerDto? GetByPhone(string phone);
        int AddAndReturnId(CustomerDto dto);

    }
}
