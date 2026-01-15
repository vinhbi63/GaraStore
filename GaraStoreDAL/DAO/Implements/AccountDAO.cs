using GaraStoreDAL.DAO.Interfaces;
using GaraStoreDAL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GaraStoreDAL.DAO;
using Microsoft.EntityFrameworkCore;

namespace GaraStoreDAL.DAO.Implements
{
    public class AccountDAO : IAccountDAO
    {
        private readonly GarageDbContext _db;

        public AccountDAO(GarageDbContext db)
        {
            _db = db;
        }

        public AccountDTO? Login(string username, string password)
        {
            return _db.Accounts
                .Include(a => a.Staff)
                .Where(a => a.AName == username && a.Password == password)
                .Select(a => new AccountDTO
                {
                    AName = a.AName,
                    Role = a.Role,
                    StaffId = a.StaffId,
                    StaffName = a.Staff != null ? a.Staff.FullName : "",
                    Position = a.Staff != null ? a.Staff.Position : ""
                })
                .FirstOrDefault();
        }
    }
}
