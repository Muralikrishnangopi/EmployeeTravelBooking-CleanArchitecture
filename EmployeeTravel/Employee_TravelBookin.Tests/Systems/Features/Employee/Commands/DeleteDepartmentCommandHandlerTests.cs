using AutoMapper;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Exceptions;
using Employee_TravelBooking.Application.Features.Employee.Commands.DeleteEmployee;
using MediatR;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBookin.Tests.Systems.Features.Employee.Commands
{
    public class DeleteDepartmentCommandHandlerTests
    {
        private readonly Mock<IMapper> mockMapper;
        private readonly Mock<IEmployeeRepository> mockEmployeeRepository;
        public DeleteDepartmentCommandHandlerTests()
        {
            mockMapper = new Mock<IMapper>();
            mockEmployeeRepository = new Mock<IEmployeeRepository>();
        }


        [Fact]
        public async Task Delete_Success()
        {
            //ARRANGE
            var mockEmployee = new Employee_TravelBooking.Domain.Employee() {
                Id=1,
                Email = "muralikrishnan@example.com",
                FullName = "Muralikrishnan M",
                Role = "Manager",
                DepartmentId = 1,
                Password = "Password123"
            };  

            mockEmployeeRepository.Setup(x=>x.GetByIdAsync(It.IsAny<int>())).ReturnsAsync(mockEmployee);
            mockEmployeeRepository.Setup(x => x.DeleteAsync(It.IsAny<Employee_TravelBooking.Domain.Employee>())).Returns(Task.CompletedTask);
            var handler=new DeleteEmployeeCommandHandler(mockMapper.Object,mockEmployeeRepository.Object);

            //ACT

            var result = await handler.Handle(new DeleteEmployeeCommand(),CancellationToken.None);

            //ASSERT

            Assert.NotNull(result);
            mockEmployeeRepository.Verify(x => x.DeleteAsync(It.IsAny<Employee_TravelBooking.Domain.Employee>()), Times.Once);
            mockEmployeeRepository.Verify(x=>x.GetByIdAsync(It.IsAny<int>()),Times.Once);
        }

        [Fact]
        public async Task DeleteEmployee_EmployeeNotFound_ThrowsNotFoundException()
        {
            // ARRANGE
            var command = new DeleteEmployeeCommand { Id = 1 };

            // Setup the mock to return null when GetByIdAsync is called (i.e., employee not found)
            mockEmployeeRepository.Setup(x => x.GetByIdAsync(command.Id)).ReturnsAsync((Employee_TravelBooking.Domain.Employee)null);

            var handler = new DeleteEmployeeCommandHandler(mockMapper.Object, mockEmployeeRepository.Object);

            // ACT & ASSERT
            var exception = await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(command, CancellationToken.None));

            // Ensure the exception message is correct
            Assert.Equal("Employee (1) was not found", exception.Message);
            mockEmployeeRepository.Verify(x => x.GetByIdAsync(command.Id), Times.Once);  // Verify that GetByIdAsync was called once
            mockEmployeeRepository.Verify(x => x.DeleteAsync(It.IsAny<Employee_TravelBooking.Domain.Employee>()), Times.Never);  // Verify DeleteAsync was never called
        }
    }
}
