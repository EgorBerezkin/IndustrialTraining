using System.Collections.Generic;
using LibraryAvtokombinat.Interfaces;
using LibraryAvtokombinat.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace TestAvtokombinat
{
    [TestClass]
    public class UnitDriverTests
    {
        // Тест 1. Получение списка водителей
        [TestMethod]
        public void TestGetAllDrivers()
        {
            var mock = new Mock<IDriverService>();
            List<Driver> drivers = new List<Driver>
            {
                new Driver { Id = 1, FIO = "Иванов Иван Иванович", Phone = "+7 (900) 111-11-11" },
                new Driver { Id = 2, FIO = "Петров Петр Петрович", Phone = "+7 (900) 222-22-22" }
            };
            mock.Setup(x => x.GetAllDrivers()).Returns(drivers);
            List<Driver> result = mock.Object.GetAllDrivers();

            Assert.AreEqual(2, result.Count);
            Assert.AreEqual("Иванов Иван Иванович", result[0].FIO);
            mock.Verify(x => x.GetAllDrivers(), Times.Once);
        }

        // Тест 2. Добавление водителя
        [TestMethod]
        public void TestAddDriver()
        {
            var mock = new Mock<IDriverService>();
            Driver driver = new Driver
            {
                FIO = "Иванов Иван Иванович",
                Phone = "+7 (900) 111-11-11"
            };
            mock.Object.AddDriver(driver);
            mock.Verify(x => x.AddDriver(driver), Times.Once);
        }

        // Тест 3. Изменение данных водителя
        [TestMethod]
        public void TestUpdateDriver()
        {
            var mock = new Mock<IDriverService>();
            Driver driver = new Driver
            {
                Id = 1,
                FIO = "Петров Петр Петрович",
                Phone = "+7 (900) 222-22-22"
            };
            mock.Object.UpdateDriver(driver);
            mock.Verify(x => x.UpdateDriver(driver), Times.Once);
        }

        // Тест 4. Удаление водителя
        [TestMethod]
        public void TestDeleteDriver()
        {
            var mock = new Mock<IDriverService>();
            mock.Object.DeleteDriver(1);
            mock.Verify(x => x.DeleteDriver(1), Times.Once);
        }

        // Тест 5. Получение пустого списка водителей
        [TestMethod]
        public void TestGetAllDriversEmpty()
        {
            var mock = new Mock<IDriverService>();
            mock.Setup(x => x.GetAllDrivers()).Returns(new List<Driver>());
            List<Driver> result = mock.Object.GetAllDrivers();
            Assert.AreEqual(0, result.Count);
            mock.Verify(x => x.GetAllDrivers(), Times.Once);
        }
    }
}
