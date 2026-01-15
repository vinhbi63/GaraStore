using GaraStoreDAL.DAO.Interfaces;
using GaraStoreDAL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaraStoreBUL.Implements
{
    public class CustomerLookupBUS
    {
        private readonly ICustomerDAO _customerDAO;

        public CustomerLookupBUS(ICustomerDAO customerDAO)
        {
            _customerDAO = customerDAO;
        }

        public int GetOrCreateCustomerId(string customerName)
        {
            var exist = _customerDAO
                .GetAll()
                .FirstOrDefault(c => c.FullName == customerName);

            if (exist != null)
                return exist.CustomerId;

            var dto = new CustomerDto
            {
                FullName = customerName
            };

            _customerDAO.Add(dto);

            // lấy lại ID vừa tạo
            return _customerDAO
                .GetAll()
                .First(c => c.FullName == customerName)
                .CustomerId;
        }
    }
}
