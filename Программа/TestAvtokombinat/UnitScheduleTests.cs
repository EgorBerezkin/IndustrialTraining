using System;
using System.Collections.Generic;
using LibraryAvtokombinat.Interfaces;
using LibraryAvtokombinat.Models;
using LibraryAvtokombinat.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace TestAvtokombinat
{
    [TestClass]
    public class UnitScheduleTests
    {
        // Тест 1. Проверка смены с окончанием раньше начала
        [TestMethod]
        public void TestShiftEndBeforeStart()
        {
            var mock = new Mock<IWorkShiftService>();
            ScheduleService service = new ScheduleService(mock.Object);

            WorkShift shift = new WorkShift
            {
                StartTime = new DateTime(2026, 12, 10, 15, 0, 0),
                EndTime = new DateTime(2026, 12, 10, 10, 0, 0),
                DriverId = 1,
                VehicleId = 1
            };
            Assert.ThrowsException<ArgumentException>(() => service.CheckShiftOverlap(shift));
        }

        // Тест 2. Получение графика за выбранную дату
        [TestMethod]
        public void TestGetScheduleByDate()
        {
            var mock = new Mock<IWorkShiftService>();
            DateTime date = new DateTime(2026, 12, 10);

            List<WorkShift> shifts = new List<WorkShift>
            {
                new WorkShift { Id = 1 },
                new WorkShift { Id = 2 }
            };

            mock.Setup(x => x.GetShiftsByDate(date)).Returns(shifts);
            ScheduleService service = new ScheduleService(mock.Object);
            List<WorkShift> result = service.GetScheduleByDate(date);

            Assert.AreEqual(2, result.Count);
            mock.Verify(x => x.GetShiftsByDate(date), Times.Once);
        }

        // Тест 3. Проверка наличия пересечения смен
        [TestMethod]
        public void TestShiftOverlapExists()
        {
            var mock = new Mock<IWorkShiftService>();

            WorkShift shift = new WorkShift
            {
                StartTime = new DateTime(2026, 12, 10, 10, 0, 0),
                EndTime = new DateTime(2026, 12, 10, 12, 0, 0),
                DriverId = 1,
                VehicleId = 1
            };

            mock.Setup(x => x.CheckShiftOverlap(shift, null)).Returns(true);
            ScheduleService service = new ScheduleService(mock.Object);
            bool result = service.CheckShiftOverlap(shift);
            Assert.AreEqual(true, result);
        }

        // Тест 4. Проверка отсутствия пересечения смен
        [TestMethod]
        public void TestShiftOverlapDoesNotExist()
        {
            var mock = new Mock<IWorkShiftService>();

            WorkShift shift = new WorkShift
            {
                StartTime = new DateTime(2026, 12, 10, 10, 0, 0),
                EndTime = new DateTime(2026, 12, 10, 12, 0, 0),
                DriverId = 1,
                VehicleId = 1
            };

            mock.Setup(x => x.CheckShiftOverlap(shift, null)).Returns(false);
            ScheduleService service = new ScheduleService(mock.Object);
            bool result = service.CheckShiftOverlap(shift);
            Assert.AreEqual(false, result);
        }

        // Тест 5. Проверка сортировки смен по времени начала
        [TestMethod]
        public void TestBuildScheduleSortsShifts()
        {
            var mock = new Mock<IWorkShiftService>();
            DateTime date = new DateTime(2026, 12, 10);

            List<WorkShift> shifts = new List<WorkShift>
            {
                new WorkShift
                {
                    Id = 1,
                    StartTime = date.AddHours(15),
                    EndTime = date.AddHours(18)
                },
                new WorkShift
                {
                    Id = 2,
                    StartTime = date.AddHours(8),
                    EndTime = date.AddHours(12)
                },
                new WorkShift
                {
                    Id = 3,
                    StartTime = date.AddHours(12),
                    EndTime = date.AddHours(14)
                }
            };
            mock.Setup(x => x.GetShiftsByDate(date)).Returns(shifts);
            ScheduleService service = new ScheduleService(mock.Object);
            List<WorkShift> result = service.BuildSchedule(date);

            Assert.AreEqual(3, result.Count);
            Assert.AreEqual(2, result[0].Id);
            Assert.AreEqual(3, result[1].Id);
            Assert.AreEqual(1, result[2].Id);
        }
    }
}
