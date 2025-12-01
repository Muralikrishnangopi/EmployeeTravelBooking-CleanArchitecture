using AutoMapper;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Features.Admin.Queries.GetAllManagers;
using Employee_TravelBooking.Application.Features.Employee.Queries.GetAllEmployee;
using Employee_TravelBooking.Domain;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBookin.Tests.Systems.Features.Admin.Queries
{
    public class GetAllManagersHandlerTests
    {
        private readonly Mock<IMapper> mockMapper;
        private readonly Mock<IEmployeeRepository> mockEmployeeRepository;
        public GetAllManagersHandlerTests()
        {
            mockEmployeeRepository = new Mock<IEmployeeRepository>();
            mockMapper = new Mock<IMapper>();
        }

        [Fact]
        public async Task GetAllMangersTests()
        {
            //ARRANGE
            var mockData = new List<Employee_TravelBooking.Domain.Employee>() { new Employee_TravelBooking.Domain.Employee { Id = 1, Email = "mkmurali@gmail.com",FullName="Muralikrishnan M",DepartmentId=1 } };
            var mockEmployeeDtos = new List<EmployeeDto>
            {
                new EmployeeDto { Id = 1, FullName = "Manager 1", Role = "Manager" },
                new EmployeeDto { Id = 2, FullName = "Manager 2", Role = "Manager" }
            };
            var handler = new GetAllManagersQueryHandler(mockMapper.Object, mockEmployeeRepository.Object);
            mockEmployeeRepository.Setup(x => x.GetAllManagers()).ReturnsAsync(mockData);
            mockMapper.Setup(mapper => mapper.Map<List<EmployeeDto>>(mockData)).Returns(mockEmployeeDtos);

            //ACT

            var result =await  handler.Handle(new GetAllManagersQuery(),CancellationToken.None);

            //ASSERT

            mockEmployeeRepository.Verify(x => x.GetAllManagers(),Times.Once);
            
            Assert.NotNull(result);
            
        }
    }
}
