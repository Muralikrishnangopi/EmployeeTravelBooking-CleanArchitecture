using AutoMapper;
using Employee_TravelBookin.Tests.MockData;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Features.Department.Queries.GetAllDepartment;
using Employee_TravelBooking.Domain;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBookin.Tests.Systems.Features.Department.Queries
{
    public class GetAllDepartmentHandlerTests
    {
        private readonly Mock<IMapper> mockMapper;
        private readonly Mock<IDepartmentRepository> mockDepartmentRepository;
        public GetAllDepartmentHandlerTests()
        {
            mockMapper = new Mock<IMapper>();
            mockDepartmentRepository = new Mock<IDepartmentRepository>();
        }

        [Fact]

        public async Task GetAllDepartmentTests()
        {
            //ARRANGE

            var mockDepartmentDto=DepartmentControllerMockData.getAllDeptMockData();
            var mockDepartment = new List<Employee_TravelBooking.Domain.Department>() { new Employee_TravelBooking.Domain.Department() { Name = "CEO OFFICE" } };

            var handler = new GetAllDeptQueryHandler(mockMapper.Object, mockDepartmentRepository.Object);
            mockDepartmentRepository.Setup(x => x.GetAllAsync()).ReturnsAsync(mockDepartment);
            mockMapper.Setup(x=>x.Map<List<DepartmentDto>>(mockDepartment)).Returns(mockDepartmentDto);

            //ACT

            var result =await handler.Handle(new GetAllDeptQuery(), CancellationToken.None);

            //ASSERT

            mockDepartmentRepository.Verify(x=>x.GetAllAsync(), Times.Once);
            Assert.IsType<List<DepartmentDto>>(result);
            Assert.NotNull(result);

        }
    }
}
