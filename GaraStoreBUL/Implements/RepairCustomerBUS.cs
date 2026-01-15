using GaraStoreDAL.DAO.Interfaces;
using GaraStoreDAL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaraStoreBUL.Implements
{
    public class RepairCustomerBUS
    {
        private readonly ICustomerDAO _customerDAO;

        public RepairCustomerBUS(ICustomerDAO customerDAO)
        {
            _customerDAO = customerDAO;
        }

        // TÌM THEO SĐT – CHƯA CÓ THÌ TẠO
        public CustomerDto GetOrCreateByPhone(string phone, CustomerDto input)
        {
            var existing = _customerDAO.GetByPhone(phone);
            if (existing != null)
                return existing;

            input.Phone = phone;
            var newId = _customerDAO.AddAndReturnId(input);
            input.CustomerId = newId;
            return input;
        }

        public CustomerDto? FindByPhone(string phone)
        {
            return _customerDAO.GetByPhone(phone);
        }
        public int CreateCustomer(CustomerDto dto)
        {
            return _customerDAO.AddAndReturnId(dto);
        }
    }
}
