using System.Collections.Generic;
using LibraryAvtokombinat.Models;

namespace LibraryAvtokombinat.Interfaces
{
    public interface IRoutePointService
    {
        List<RoutePoint> GetPointsByRouteId(int routeId);
        void AddPoint(RoutePoint point);
        void UpdatePoint(RoutePoint point);
        void DeletePoint(int id);
    }
}
