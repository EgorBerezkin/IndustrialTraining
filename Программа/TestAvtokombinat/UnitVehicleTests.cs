using System;
using System.Collections.Generic;
using LibraryAvtokombinat.Interfaces;
using LibraryAvtokombinat.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace TestAvtokombinat
{
    [TestClass]
    public class UnitVehicleTests
    {
        // Тест 1. Получение списка транспортных средств
        [TestMethod]
        public void TestGetAllVehicles()
        {
            Mock<IVehicleService> mock = new Mock<IVehicleService>();
            mock.Setup(x => x.GetAllVehicles())
                .Returns(new List<Vehicle>
                {
                    new Vehicle
                    {
                        Id = 1,
                        Brand = "ГАЗель",
                        RegistrationNumber = "А123АА69"
                    },
                    new Vehicle
                    {
                        Id = 2,
                        Brand = "ПАЗ",
                        RegistrationNumber = "В456ВВ69"
                    }
                });
            List<Vehicle> result = mock.Object.GetAllVehicles();
            Assert.AreEqual(2, result.Count);
            Assert.AreEqual("ГАЗель", result[0].Brand);
            Assert.AreEqual("ПАЗ", result[1].Brand);
            mock.Verify(x => x.GetAllVehicles(), Times.Once);
        }

        // Тест 2. Добавление транспортного средства
        [TestMethod]
        public void TestAddVehicle()
        {
            Mock<IVehicleService> mock = new Mock<IVehicleService>();
            Vehicle vehicle = new Vehicle
            {
                Brand = "ГАЗель",
                RegistrationNumber = "А123АА69"
            };
            mock.Object.AddVehicle(vehicle);
            mock.Verify(x => x.AddVehicle(vehicle), Times.Once);
        }

        // Тест 3. Изменение транспортного средства
        [TestMethod]
        public void TestUpdateVehicle()
        {
            Mock<IVehicleService> mock = new Mock<IVehicleService>();
            Vehicle vehicle = new Vehicle
            {
                Id = 1,
                Brand = "ПАЗ",
                RegistrationNumber = "В456ВВ69"
            };
            mock.Object.UpdateVehicle(vehicle);
            mock.Verify(x => x.UpdateVehicle(vehicle), Times.Once);
        }

        // Тест 4. Удаление транспортного средства
        [TestMethod]
        public void TestDeleteVehicle()
        {
            Mock<IVehicleService> mock = new Mock<IVehicleService>();
            int vehicleId = 1;
            mock.Object.DeleteVehicle(vehicleId);
            mock.Verify(x => x.DeleteVehicle(vehicleId), Times.Once);
        }

        // Тест 5. Получение пустого списка транспортных средств
        [TestMethod]
        public void TestGetAllVehiclesEmpty()
        {
            Mock<IVehicleService> mock = new Mock<IVehicleService>();
            mock.Setup(x => x.GetAllVehicles()).Returns(new List<Vehicle>());
            List<Vehicle> result = mock.Object.GetAllVehicles();
            Assert.AreEqual(0, result.Count);
            mock.Verify(x => x.GetAllVehicles(), Times.Once);
        }
    }
}
