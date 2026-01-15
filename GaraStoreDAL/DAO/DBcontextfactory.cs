using GaraStoreDAL.DAO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Configuration;
using System.IO;

namespace GaraStoreDAL.DAO
{
    public class GarageDbContextFactory
        : IDesignTimeDbContextFactory<GarageDbContext>
    {
        internal static object Create()
        {
            throw new NotImplementedException();
        }

        public GarageDbContext CreateDbContext(string[] args)
        {
            // Đọc App.config của startup project (GaraStoreAPP) từ output folder
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;

            var configPath = Path.Combine(baseDir, "GaraStoreAPP.dll.config");
            if (!File.Exists(configPath))
                throw new Exception(
                    $"Không thấy GaraStoreAPP.dll.config trong: {baseDir}. Hãy Build GaraStoreAPP trước.");

            var map = new ExeConfigurationFileMap
            {
                ExeConfigFilename = configPath
            };

            var cfg = ConfigurationManager
                .OpenMappedExeConfiguration(map, ConfigurationUserLevel.None);

            var cs = cfg.ConnectionStrings
                .ConnectionStrings["GarageDb"]
                ?.ConnectionString;

            if (string.IsNullOrWhiteSpace(cs))
                throw new Exception(
                    "Không tìm thấy connection string 'GarageDb' trong GaraStoreAPP.dll.config");

            var options = new DbContextOptionsBuilder<GarageDbContext>()
                .UseMySQL(cs)
                .Options;

            return new GarageDbContext(options);
        }
    }
}
