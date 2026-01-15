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
    public class PartBUS : IPartBUS
    {
        private readonly IPartDAO _partDAO;

        public PartBUS(IPartDAO partDAO)
        {
            _partDAO = partDAO;
        }

        public List<PartDto> LoadAll()
        {
            return _partDAO.GetAll();
        }

        public void Commit(List<PartDto> parts, List<int> deletedIds)
        {
            // Xóa
            foreach (var id in deletedIds.Distinct())
            {
                _partDAO.Delete(id);
            }

            // Thêm / sửa
            foreach (var p in parts)
            {
                if (p.PartId == 0)
                    _partDAO.Add(p);
                else
                    _partDAO.Update(p);
            }
        }

    }
}
