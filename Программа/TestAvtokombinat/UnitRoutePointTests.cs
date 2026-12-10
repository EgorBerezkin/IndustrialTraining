using System;
using LibraryAvtokombinat.Interfaces;
using LibraryAvtokombinat.Models;
using LibraryAvtokombinat.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace TestAvtokombinat
{
    [TestClass]
    public class UnitRoutePointTests
    {
        private IRoutePointService service = new RoutePointService();
        // Проверка передачи пустой точки
        [TestMethod]
        public void AddPoint_NullPoint_ThrowsArgumentNullException()
        {
            Assert.ThrowsException<ArgumentNullException>(() => service.AddPoint(null));
        }

        // Проверка некорректного ID маршрута
        [TestMethod]
        public void AddPoint_InvalidRouteId_ThrowsArgumentException()
        {
            RoutePoint point = new RoutePoint
            {
                RouteId = 0,
                CityName = "Торжок",
                PointName = "Автовокзал",
                SequenceNumber = 1,
                PointTypeId = 1
            };
            Assert.ThrowsException<ArgumentException>(() => service.AddPoint(point));
        }

        // Проверка отсутствия названия города
        [TestMethod]
        public void AddPoint_EmptyCityName_ThrowsArgumentException()
        {
            RoutePoint point = new RoutePoint
            {
                RouteId = 1,
                CityName = "",
                PointName = "Автовокзал",
                SequenceNumber = 1,
                PointTypeId = 1
            };
            Assert.ThrowsException<ArgumentException>(() => service.AddPoint(point));
        }
    }
}
