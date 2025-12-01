using AutoMapper;
using Employee_TravelBookin.Tests.MockData;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Features.Employee.Queries.GetAllEmployee;
using Employee_TravelBooking.Application.Features.Employee.Queries.GetAllEmployeesForManager;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBookin.Tests.Systems.Features.Employee.Queries
{
    public class GetAllEmployeesForManagerQueryHandlerTests
    {
        private readonly Mock<IMapper> mockMapper;
        private readonly Mock<IEmployeeRepository> mockEmployeeRepository;
        public GetAllEmployeesForManagerQueryHandlerTests()
        {
            mockMapper = new Mock<IMapper>();
            mockEmployeeRepository=new Mock<IEmployeeRepository>();
        }

        [Fact]
        public async Task GetAllEmployeesForManager_Return_Success()
        {
            //ARRANGE

            var mockEmployees = new List<Employee_TravelBooking.Domain.Employee>() { new Employee_TravelBooking.Domain.Employee() { Id = 1, Email = "mkmurali2019@gmail.com", FullName = "Muralikrishnan M", Role = "Manager", DepartmentId = 1 } };
            var mockEmployeeData=EmployeeControllerMockData.getMockData();
            mockEmployeeRepository.Setup(x=>x.GetEmployeesByManagerIdAsync(It.IsAny<int>())).ReturnsAsync(mockEmployees);
            mockMapper.Setup(x=>x.Map<List<EmployeeDto>>(mockEmployees)).Returns(mockEmployeeData);
            var handler=new GetAllEmployeesForManagerQueryHandler(mockMapper.Object,mockEmployeeRepository.Object);

            //ACT

            var result = await handler.Handle(new GetAllEmployeesForManagerQuery(),CancellationToken.None);

            //ASSERT

            Assert.NotNull(result);
            Assert.IsType<List<EmployeeDto>>(result);
            mockEmployeeRepository.Verify(x => x.GetEmployeesByManagerIdAsync(It.IsAny<int>()), Times.Once);
        }
    }
}
