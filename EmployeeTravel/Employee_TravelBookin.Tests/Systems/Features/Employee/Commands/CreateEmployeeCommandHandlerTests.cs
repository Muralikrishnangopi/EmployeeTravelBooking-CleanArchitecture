using AutoMapper;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Exceptions;
using Employee_TravelBooking.Application.Features.Employee.Commands.CreateEmployee;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBookin.Tests.Systems.Features.Employee.Commands
{
    public class CreateEmployeeCommandHandlerTests
    {
        private readonly Mock<IMapper> mockMapper;
        private readonly Mock<IEmployeeRepository> mockEmployeeRepository;

        public CreateEmployeeCommandHandlerTests()
        {
            mockMapper = new Mock<IMapper>();
            mockEmployeeRepository = new Mock<IEmployeeRepository>();
        }

        [Fact]
        public async Task CreateEmployee_Success()
        {
            var command = new CreateEmployeeCommand
            {
                Email = "muralikrishnan@example.com",
                FullName = "Muralikrishnan M",
                Role = "Manager",
                DepartmentId = 1,
                Password = "Password123"
            };

            var employeeToCreate = new Employee_TravelBooking.Domain.Employee
            {
                Email = command.Email,
                FullName = command.FullName,
                Role = command.Role,
                DepartmentId = 1
            };

            var employeeId = 1;  // Assuming this ID is generated after creating the employee
            mockEmployeeRepository.Setup(x => x.CheckEmailExistsAsync(command.Email)).ReturnsAsync(false);

            mockMapper.Setup(m => m.Map<Employee_TravelBooking.Domain.Employee>(command)).Returns(employeeToCreate);

            mockEmployeeRepository.Setup(x => x.CreateAsync(It.IsAny<Employee_TravelBooking.Domain.Employee>())).Returns(Task.CompletedTask); // Assuming CreateAsync creates the employee and returns the entity with an Id

            var handler = new CreateEmployeeCommandHandler(mockMapper.Object, mockEmployeeRepository.Object);

            // ACT
            var result = await handler.Handle(command, CancellationToken.None);

            // ASSERT
            Assert.NotNull(result);  // Ensure the returned Id is correct
            mockEmployeeRepository.Verify(x => x.CheckEmailExistsAsync(command.Email), Times.Once);  // Ensure CheckEmailExistsAsync was called once
            mockEmployeeRepository.Verify(x => x.CreateAsync(employeeToCreate), Times.Once);  // Ensure CreateAsync was called once
        }

        [Fact]
        public async Task CreateEmployeeFailure()
        {
            // ARRANGE
            var command = new CreateEmployeeCommand
            {
                Email = "muralikrishnan@example.com",
                FullName = "Muralikrishnan M",
                Role = "Manager",
                DepartmentId = 1,
                Password = "Password123"
            };

            // Mock the scenario where the email already exists
            mockEmployeeRepository.Setup(x => x.CheckEmailExistsAsync(command.Email)).ReturnsAsync(true);

            var handler = new CreateEmployeeCommandHandler(mockMapper.Object, mockEmployeeRepository.Object);

            // ACT & ASSERT
            var exception = await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(command, CancellationToken.None));
            Assert.Equal("Email Already Exist!!!", exception.Message);  // Ensure the correct exception message
            mockEmployeeRepository.Verify(x => x.CheckEmailExistsAsync(command.Email), Times.Once);  // Ensure CheckEmailExistsAsync was called once
            mockEmployeeRepository.Verify(x => x.CreateAsync(It.IsAny<Employee_TravelBooking.Domain.Employee>()), Times.Never);
        }
    }
}

