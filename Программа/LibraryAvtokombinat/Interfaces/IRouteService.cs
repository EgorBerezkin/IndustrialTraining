using System.Collections.Generic;
using LibraryAvtokombinat.Models;

namespace LibraryAvtokombinat.Interfaces
{
    public interface IRouteService
    {
        List<Route> GetAllRoutes();
        Route GetRouteById(int id);
        void AddRoute(Route route);
        void UpdateRoute(Route route);
        void DeleteRoute(int id);
        int SaveRoute(string routeName, List<RoutePoint> points, int? routeId = null);
    }
}
