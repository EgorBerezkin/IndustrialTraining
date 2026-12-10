using System.Collections.Generic;
using LibraryAvtokombinat.Models;

namespace LibraryAvtokombinat.Interfaces
{
    public interface IVehicleService
    {
        List<Vehicle> GetAllVehicles();
        void AddVehicle(Vehicle vehicle);
        void UpdateVehicle(Vehicle vehicle);
        void DeleteVehicle(int id);
    }
}
