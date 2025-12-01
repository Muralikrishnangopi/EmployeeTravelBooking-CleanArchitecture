using AutoMapper;
using Employee_TravelBookin.Tests.MockData;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Features.Employee.Queries.GetAllEmployee;
using Employee_TravelBooking.Domain;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBookin.Tests.Systems.Features.Employee.Queries
{
    public class GetAllEmployeesQueryHandlerTests
    {
        private readonly Mock<IMapper> mockMapper;
        private readonly Mock<IEmployeeRepository> mockEmployeeRepository;
        public GetAllEmployeesQueryHandlerTests()
        {
            mockMapper = new Mock<IMapper>();
            mockEmployeeRepository = new Mock<IEmployeeRepository>();
        }

        [Fact]
        public async Task GetAllEmployeesTest_Success()
        {
            //ARRANGE

            var mockEmployeesDto =EmployeeControllerMockData.getMockData();
            var mockEmployees = new List<Employee_TravelBooking.Domain.Employee>() { new Employee_TravelBooking.Domain.Employee() { Id = 1, Email = "mkmurali2019@gmail.com", FullName = "Muralikrishnan M", Role = "Manager", DepartmentId = 1 } };
            mockMapper.Setup(x=>x.Map<List<EmployeeDto>>(mockEmployees)).Returns(mockEmployeesDto);
            mockEmployeeRepository.Setup(x => x.GetAllAsync()).ReturnsAsync(mockEmployees);
            var handler = new GetAllEmployeesQueryHandler(mockMapper.Object, mockEmployeeRepository.Object);

            //ACT

            var result = await handler.Handle(new GetEmployeesQuery(), CancellationToken.None);

            //ASSERT

            mockEmployeeRepository.Verify(x => x.GetAllAsync(),Times.Once);
            Assert.NotNull(result);
            Assert.IsType<List<EmployeeDto>>(result);
        }
    }
}
