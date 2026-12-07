using System;

namespace LibraryAvtokombinat.Models
{
    public class WorkShift
    {
        public int Id { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int DriverId { get; set; }
        public int VehicleId { get; set; }
        public int? RouteId { get; set; }
    }
}
