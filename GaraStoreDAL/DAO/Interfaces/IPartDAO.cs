using GaraStoreDAL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaraStoreDAL.DAO.Interfaces
{
    public interface IPartDAO
    {
        List<PartDto> GetAll();
        PartDto? GetById(int id);

        void Add(PartDto dto);
        void Update(PartDto dto);
        void Delete(int id);
    }
}
