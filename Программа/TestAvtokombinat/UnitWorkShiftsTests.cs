using System;
using LibraryAvtokombinat.Models;
using LibraryAvtokombinat.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace TestAvtokombinat
{
    [TestClass]
    public class UnitWorkShiftsTests
    {
        // Тест 1. Добавление смены с окончанием раньше начала
        [TestMethod]
        public void TestAddShiftInvalidTime()
        {
            WorkShiftService service = new WorkShiftService();
            WorkShift shift = new WorkShift
            {
                StartTime = new DateTime(2026, 12, 10, 18, 0, 0),
                EndTime = new DateTime(2026, 12, 10, 12, 0, 0),
                DriverId = 1,
                VehicleId = 1
            };
            Assert.ThrowsException<ArgumentException>(() => service.AddShift(shift));
        }

        // Тест 2. Изменение смены с окончанием раньше начала
        [TestMethod]
        public void TestUpdateShiftInvalidTime()
        {
            WorkShiftService service = new WorkShiftService();
            WorkShift shift = new WorkShift
            {
                Id = 1,
                StartTime = new DateTime(2026, 12, 10, 20, 0, 0),
                EndTime = new DateTime(2026, 12, 10, 14, 0, 0),
                DriverId = 1,
                VehicleId = 1
            };
            Assert.ThrowsException<ArgumentException>(() => service.UpdateShift(shift));
        }

        // Тест 3. Добавление смены с одинаковым временем начала и окончания
        [TestMethod]
        public void TestAddShiftEqualTime()
        {
            WorkShiftService service = new WorkShiftService();
            WorkShift shift = new WorkShift
            {
                StartTime = new DateTime(2026, 12, 10, 12, 0, 0),
                EndTime = new DateTime(2026, 12, 10, 12, 0, 0),
                DriverId = 1,
                VehicleId = 1
            };
            Assert.ThrowsException<ArgumentException>(() => service.AddShift(shift));
        }

        // Тест 4. Изменение смены с одинаковым временем начала и окончания
        [TestMethod]
        public void TestUpdateShiftEqualTime()
        {
            WorkShiftService service = new WorkShiftService();
            WorkShift shift = new WorkShift
            {
                Id = 1,
                StartTime = new DateTime(2026, 12, 10, 15, 0, 0),
                EndTime = new DateTime(2026, 12, 10, 15, 0, 0),
                DriverId = 1,
                VehicleId = 1
            };
            Assert.ThrowsException<ArgumentException>(() => service.UpdateShift(shift));
        }
    }
}
