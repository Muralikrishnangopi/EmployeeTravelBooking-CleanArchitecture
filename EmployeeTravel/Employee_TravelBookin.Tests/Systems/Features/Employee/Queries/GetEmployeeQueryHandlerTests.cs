using AutoMapper;
using Employee_TravelBookin.Tests.Mock;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Exceptions;
using Employee_TravelBooking.Application.Features.Employee.Queries.GetAllEmployee;
using Employee_TravelBooking.Application.Features.Employee.Queries.GetEmployee;
using Employee_TravelBooking.Domain;
using Moq;


namespace Employee_TravelBookin.Tests.Systems.Features.Employee.Queries
{
    public class GetEmployeeQueryHandlerTests
    {
        private readonly Mock<IMapper> mockMapper;
        private readonly Mock<IEmployeeRepository> mockEmployeeRepository;
        public GetEmployeeQueryHandlerTests()
        {
            mockMapper = new Mock<IMapper>();
            mockEmployeeRepository = new Mock<IEmployeeRepository>();
        }

        [Fact]

        public async Task GetEmployeeHandlerTestSuccess()
        {
            //ARRANGE
            var mockEmployee=new Employee_TravelBooking.Domain.Employee() { Id = 1, Email = "mkmurali2019@gmail.com", FullName = "Muralikrishnan M", Role = "Manager", DepartmentId = 1 };
            var mockEmployeeDto = new EmployeeDto() { Id = 1, Email = "mkmurali2019@gmail.com", FullName = "Muralikrishnan M", Role = "Manager", DepartmentId = 1 };
            // Mock repository to return an employee when GetEmployeeByIdWithDepartment is called with the provided Id
            mockEmployeeRepository.Setup(repo => repo.getEmployeeByIdWithDepartment(It.IsAny<int>()))
                                  .ReturnsAsync(mockEmployee);

            // Mock the mapper to map the employee to EmployeeDto
            mockMapper.Setup(mapper => mapper.Map<EmployeeDto>(mockEmployee)).Returns(mockEmployeeDto);

            var handler = new GetEmployeeQueryHandler(mockMapper.Object, mockEmployeeRepository.Object);

            // ACT
            var result = await handler.Handle(new GetEmployeeQuery() , CancellationToken.None);



            //ASSERT

            Assert.IsType<EmployeeDto>(result);
            Assert.NotNull(result);
            mockEmployeeRepository.Verify(x => x.getEmployeeByIdWithDepartment(It.IsAny<int>()), Times.Once);
        }

        [Fact]
        public async Task GetEmployeeHandlerTestFailure()
        {
            //ARRANGE
            var mockEmployee = new Employee_TravelBooking.Domain.Employee() { Id = 1, Email = "mkmurali2019@gmail.com", FullName = "Muralikrishnan M", Role = "Manager", DepartmentId = 1 };
            var mockEmployeeDto = new EmployeeDto() { Id = 1, Email = "mkmurali2019@gmail.com", FullName = "Muralikrishnan M", Role = "Manager", DepartmentId = 1 };
            // Mock repository to return an employee when GetEmployeeByIdWithDepartment is called with the provided Id
            mockEmployeeRepository.Setup(repo => repo.getEmployeeByIdWithDepartment(It.IsAny<int>()))
                                         .ReturnsAsync((Employee_TravelBooking.Domain.Employee)null!);
            var handler = new GetEmployeeQueryHandler(mockMapper.Object,mockEmployeeRepository.Object);
            //ACT && ASSERT

            var result = await Assert.ThrowsAsync<NotFoundException>(()=>handler.Handle(new GetEmployeeQuery(),CancellationToken.None));

            mockMapper.Verify(x => x.Map<EmployeeDto>(result),Times.Never);
            mockEmployeeRepository.Verify(x => x.getEmployeeByIdWithDepartment(It.IsAny<int>()), Times.Once);
        }
    }
}
