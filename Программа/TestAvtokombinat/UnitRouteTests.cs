using System;
using System.Collections.Generic;
using LibraryAvtokombinat.Interfaces;
using LibraryAvtokombinat.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace TestAvtokombinat
{
    [TestClass]
    public class UnitRouteTests
    {
        // Тест 1. Получение списка маршрутов
        [TestMethod]
        public void TestGetAllRoutes()
        {
            var mock = new Mock<IRouteService>();
            List<Route> routes = new List<Route>
            {
                new Route { Id = 1, Name = "Маршрут №1" },
                new Route { Id = 2, Name = "Маршрут №2" }
            };
            mock.Setup(x => x.GetAllRoutes()).Returns(routes);
            IRouteService service = mock.Object;
            List<Route> result = service.GetAllRoutes();

            Assert.AreEqual(2, result.Count);
            Assert.AreEqual("Маршрут №1", result[0].Name);
            mock.Verify(x => x.GetAllRoutes(), Times.Once);
        }

        // Тест 2. Получение маршрута по ID
        [TestMethod]
        public void TestGetRouteById()
        {
            var mock = new Mock<IRouteService>();
            Route route = new Route
            {
                Id = 1,
                Name = "Маршрут №1"
            };
            mock.Setup(x => x.GetRouteById(1)).Returns(route);
            IRouteService service = mock.Object;
            Route result = service.GetRouteById(1);

            Assert.AreEqual(1, result.Id);
            Assert.AreEqual("Маршрут №1", result.Name);
        }

        // Тест 3. Проверка добавления маршрута
        [TestMethod]
        public void TestAddRoute()
        {
            var mock = new Mock<IRouteService>();
            Route route = new Route
            {
                Id = 1,
                Name = "Маршрут №1"
            };
            IRouteService service = mock.Object;
            service.AddRoute(route);
            mock.Verify(x => x.AddRoute(route), Times.Once);
        }

        // Тест 4. Проверка изменения маршрута
        [TestMethod]
        public void TestUpdateRoute()
        {
            var mock = new Mock<IRouteService>();
            Route route = new Route
            {
                Id = 1,
                Name = "Обновлённый маршрут"
            };
            IRouteService service = mock.Object;
            service.UpdateRoute(route);
            mock.Verify(x => x.UpdateRoute(route), Times.Once);
        }

        // Тест 5. Проверка сохранения маршрута с недостаточным количеством точек
        [TestMethod]
        public void TestSaveRouteInvalidPoints()
        {
            var mock = new Mock<IRouteService>();
            List<RoutePoint> points = new List<RoutePoint>
            {
                new RoutePoint
                {
                    CityName = "Торжок",
                    PointName = "Автовокзал",
                    PointTypeId = 1,
                    SequenceNumber = 1
                }
            };
            mock.Setup(x => x.SaveRoute("Маршрут №1", points, null)).Throws(new ArgumentException("Маршрут должен содержать минимум две точки."));
            IRouteService service = mock.Object;
            Assert.ThrowsException<ArgumentException>(() => service.SaveRoute("Маршрут №1", points, null));
        }
    }
}
