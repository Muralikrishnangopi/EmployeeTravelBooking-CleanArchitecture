using AutoMapper;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Exceptions;
using Employee_TravelBooking.Application.Features.Department.Commands.DeleteDepartment;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBookin.Tests.Systems.Features.Department.Commands
{
    public class DeleteDepartmentCommandHanlderTests
    {
        private readonly Mock<IDepartmentRepository> mockDepartmentRepository;
        public DeleteDepartmentCommandHanlderTests()
        {
            mockDepartmentRepository = new Mock<IDepartmentRepository>();
        }

        [Fact]
        public async Task DeleteDepartmentCommandTestsIsSuccess()
        {
            //ARRANGE

            var mockDepartment=new Employee_TravelBooking.Domain.Department() { Id=1,Name="HR"};
            mockDepartmentRepository.Setup(x => x.GetByIdAsync(It.IsAny<int>())).ReturnsAsync(mockDepartment);
            mockDepartmentRepository.Setup(x => x.DeleteAsync(It.IsAny<Employee_TravelBooking.Domain.Department>())).Returns(Task.CompletedTask);
            var handler =new DeleteDepartmentCommandHandler(mockDepartmentRepository.Object);

            //ACT

            await handler.Handle(new DeleteDepartmentCommand(),CancellationToken.None);

            //ASSERT

            mockDepartmentRepository.Verify(x=>x.GetByIdAsync(It.IsAny<int>()),Times.Once);
            mockDepartmentRepository.Verify(x=>x.DeleteAsync(It.IsAny<Employee_TravelBooking.Domain.Department>()),Times.Once);
            
        }

        [Fact]
        public async Task Handle_ShouldThrowNotFoundException_WhenDepartmentDoesNotExist()
        {
            // Arrange
            var mockdepartment =new Employee_TravelBooking.Domain.Department() { Id=1,Name="HR"};
            mockDepartmentRepository.Setup(repo => repo.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Employee_TravelBooking.Domain.Department)null!);
            var handler = new DeleteDepartmentCommandHandler(mockDepartmentRepository.Object);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(new DeleteDepartmentCommand() { Id=mockdepartment.Id}, CancellationToken.None));
            Assert.Equal("Department "+"("+mockdepartment.Id+")" + " was not found", exception.Message);
        }
    }
}

