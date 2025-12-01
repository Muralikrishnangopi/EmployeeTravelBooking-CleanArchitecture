using AutoMapper;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Exceptions;
using Employee_TravelBooking.Application.Features.Employee.Commands.UpdateEmployee;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBookin.Tests.Systems.Features.Employee.Commands
{
    public class UpdateEmployeeCommandHandlerTests
    {
        private readonly Mock<IMapper> mockMapper;
        private readonly Mock<IEmployeeRepository> mockEmployeeRepository;
        public UpdateEmployeeCommandHandlerTests()
        {
            mockMapper = new Mock<IMapper>();
            mockEmployeeRepository=new Mock<IEmployeeRepository>();
        }

        [Fact]
        public async Task UpdateEmployeeShould_ReturnSuccess()
        {
            //ARRANGE

            var mockEmployee = new Employee_TravelBooking.Domain.Employee()
            {
                Id = 1,
                Email = "muralikrishnan@example.com",
                FullName = "Muralikrishnan M",
                Role = "Manager",
                DepartmentId = 1,
                Password = "Password123"
            };
            var mockUpdateEmployee = new UpdateEmployeeCommand
            {
                Id = 1,
                Email = "muralikrishnan@example.com",
                FullName = "Muralikrishnan M",
                Role = "Manager",
                DepartmentId = 1,
                Password = "Password123"
            };
            mockEmployeeRepository.Setup(x=>x.GetByIdAsync(It.IsAny<int>())).ReturnsAsync(mockEmployee);
            mockEmployeeRepository.Setup(x => x.UpdateAsync(It.IsAny<Employee_TravelBooking.Domain.Employee>())).Returns(Task.CompletedTask);
            mockMapper.Setup(x=>x.Map<Employee_TravelBooking.Domain.Employee>(mockUpdateEmployee)).Returns(mockEmployee);
            var handler=new UpdateEmployeeCommandHandler(mockMapper.Object,mockEmployeeRepository.Object);

            //ACT

            var result = await handler.Handle(mockUpdateEmployee, CancellationToken.None);

            //ASSERT

            mockEmployeeRepository.Verify(x=>x.GetByIdAsync(It.IsAny<int>()),Times.Once);
            mockEmployeeRepository.Verify(x => x.UpdateAsync(It.IsAny<Employee_TravelBooking.Domain.Employee>()), Times.Once);
            mockMapper.Verify(x => x.Map<Employee_TravelBooking.Domain.Employee>(mockUpdateEmployee), Times.Once);
        }

        [Fact]
        public async Task Update_Employee_Command_Failure()
        {
            //ARRANGE

            var mockEmployee = new Employee_TravelBooking.Domain.Employee()
            {
                Id = 1,
                Email = "muralikrishnan@example.com",
                FullName = "Muralikrishnan M",
                Role = "Manager",
                DepartmentId = 1,
                Password = "Password123"
            };
            var mockUpdateEmployee = new UpdateEmployeeCommand
            {
                Id = 1,
                Email = "muralikrishnan@example.com",
                FullName = "Muralikrishnan M",
                Role = "Manager",
                DepartmentId = 1,
                Password = "Password123"
            };
            mockEmployeeRepository.Setup(x => x.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Employee_TravelBooking.Domain.Employee)null!);
            var handler=new UpdateEmployeeCommandHandler(mockMapper.Object,mockEmployeeRepository.Object);

            //ACT

            var result =await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(mockUpdateEmployee,CancellationToken.None));
            Assert.NotNull(result);
            Assert.Equal("Employee Not Found", result.Message);
            mockMapper.Verify(x => x.Map<Employee_TravelBooking.Domain.Employee>(mockUpdateEmployee), Times.Never);
            mockEmployeeRepository.Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
            mockEmployeeRepository.Verify(x => x.UpdateAsync(It.IsAny<Employee_TravelBooking.Domain.Employee>()), Times.Never);
        }
    }
}
