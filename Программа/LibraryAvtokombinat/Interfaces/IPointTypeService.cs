using System.Collections.Generic;
using LibraryAvtokombinat.Models;

namespace LibraryAvtokombinat.Interfaces
{
    public interface IPointTypeService
    {
        List<PointType> GetAllPointTypes();
    }
}
