using GaraStoreDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GaraStoreDAL.DTO;

namespace GaraStoreDAL.DAO.Interfaces
{
    public interface IAccountDAO
    {
        AccountDTO? Login(string username, string password);
    }
}
