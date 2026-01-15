using GaraStoreDAL.DAO.Interfaces;
using GaraStoreDAL.DTO;
using GaraStoreDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaraStoreDAL.DAO.Implements
{
    public class PartDAO : IPartDAO
    {
        private readonly GarageDbContext _db;

        public PartDAO(GarageDbContext db)
        {
            _db = db;
        }

        public List<PartDto> GetAll()
        {
            return _db.Parts
                .Select(p => new PartDto
                {
                    PartId = p.PartId,
                    PartName = p.PartName,
                    UnitPrice = p.UnitPrice,
                    StockQuantity = p.StockQuantity,
                    Description = p.Description
                })
                .ToList();
        }

        public PartDto? GetById(int id)
        {
            return _db.Parts
                .Where(p => p.PartId == id)
                .Select(p => new PartDto
                {
                    PartId = p.PartId,
                    PartName = p.PartName,
                    UnitPrice = p.UnitPrice,
                    StockQuantity = p.StockQuantity,
                    Description = p.Description
                })
                .FirstOrDefault();
        }

        public void Add(PartDto dto)
        {
            _db.Parts.Add(new Part
            {
                PartName = dto.PartName,
                UnitPrice = dto.UnitPrice,
                StockQuantity = dto.StockQuantity,
                Description = dto.Description
            });

            _db.SaveChanges();
        }

        public void Update(PartDto dto)
        {
            var p = _db.Parts.First(x => x.PartId == dto.PartId);

            p.PartName = dto.PartName;
            p.UnitPrice = dto.UnitPrice;
            p.StockQuantity = dto.StockQuantity;
            p.Description = dto.Description;

            _db.SaveChanges();
        }

        public void Delete(int id)
        {
            var p = _db.Parts.FirstOrDefault(x => x.PartId == id);
            if (p != null)
            {
                _db.Parts.Remove(p);
                _db.SaveChanges();
            }
        }
    }
}
