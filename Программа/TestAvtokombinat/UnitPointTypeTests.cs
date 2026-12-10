using System.Collections.Generic;
using LibraryAvtokombinat.Interfaces;
using LibraryAvtokombinat.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace TestAvtokombinat
{
    [TestClass]
    public class UnitPointTypeTests
    {
        // Проверка получения списка типов точек
        [TestMethod]
        public void GetAllPointTypes_ReturnsPointTypes()
        {
            Mock<IPointTypeService> mock = new Mock<IPointTypeService>();
            mock.Setup(x => x.GetAllPointTypes())
                .Returns(new List<PointType>
                {
                    new PointType { Id = 1, Name = "Начальная" },
                    new PointType { Id = 2, Name = "Промежуточная" },
                    new PointType { Id = 3, Name = "Конечная" }
                });
            IPointTypeService service = mock.Object;
            List<PointType> result = service.GetAllPointTypes();

            Assert.AreEqual(3, result.Count);
            Assert.AreEqual("Начальная", result[0].Name);
            Assert.AreEqual("Промежуточная", result[1].Name);
            Assert.AreEqual("Конечная", result[2].Name);
            mock.Verify(x => x.GetAllPointTypes(), Times.Once);
        }
    }
}
