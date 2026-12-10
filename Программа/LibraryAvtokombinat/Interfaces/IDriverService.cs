using System.Collections.Generic;
using LibraryAvtokombinat.Models;

namespace LibraryAvtokombinat.Interfaces
{
    public interface IDriverService
    {
        List<Driver> GetAllDrivers();
        void AddDriver(Driver driver);
        void UpdateDriver(Driver driver);
        void DeleteDriver(int id);
    }
}
