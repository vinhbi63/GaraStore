using GaraStoreBUL.Interfaces;
using GaraStoreDAL.DAO.Interfaces;
using GaraStoreDAL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaraStoreBUL.Implements
{
    
    public class CustomerBUS : ICustomerBUS
    {
        private readonly ICustomerDAO _customerDAO;

        public CustomerBUS(ICustomerDAO customerDAO)
        {
            _customerDAO = customerDAO;
        }


        public List<CustomerDto> LoadAll()
        {
            return _customerDAO.GetAll();
        }


        public CustomerDto? GetById(int id)
        {
            if (id <= 0) return null;
            return _customerDAO.GetById(id);
        }


        public void Add(CustomerDto dto)
        {
            _customerDAO.Add(dto);
        }


        public void Update(CustomerDto dto)
        {
            _customerDAO.Update(dto);
        }

        public bool Delete(int id)
        {
            return _customerDAO.Delete(id);
        }


        public void Commit(List<CustomerDto> customers, List<int> deletedIds)
        {
            // 1. XÓA
            foreach (var id in deletedIds.Distinct())
            {
                _customerDAO.Delete(id);
            }

            // 2. ADD / UPDATE
            foreach (var c in customers)
            {
                if (c.CustomerId == 0)
                    _customerDAO.Add(c);
                else
                    _customerDAO.Update(c);
            }
        }
    }
}
