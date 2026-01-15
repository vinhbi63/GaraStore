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
    public class AccountBUS : IAccountBUS
    {
        private readonly IAccountDAO _accountDAO;

        // Inject DAO (đúng kiến trúc)
        public AccountBUS (IAccountDAO accountDAO)
        {
            _accountDAO = accountDAO;
        }

        public AccountDTO? Login(string username, string password)
        {
            // Validate input (BLL chịu trách nhiệm)
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
                return null;

            // (Sau này có thể hash password tại đây)
            return _accountDAO.Login(username, password);
        }
    }
}
