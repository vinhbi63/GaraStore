using GaraStoreDAL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaraStoreBUL.Interfaces
{
    public interface IPartBUS
    {
        List<PartDto> LoadAll();
        void Commit(List<PartDto> parts, List<int> deletedIds);
    }

}
