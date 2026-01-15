using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GaraStoreDAL.DAO;
using Microsoft.EntityFrameworkCore;

namespace GaraStoreAPP
{
    public static class DbContextFactory
    {
        public static GarageDbContext Create()
        {
            var cs = ConfigurationManager
                .ConnectionStrings["GarageDb"]
                ?.ConnectionString;

            if (string.IsNullOrWhiteSpace(cs))
                throw new Exception(
                    "Không tìm thấy connection string 'GarageDb' trong App.config.");

            var options = new DbContextOptionsBuilder<GarageDbContext>()
                .UseMySQL(cs)
                .Options;

            return new GarageDbContext(options);
        }
    }
}
