using Employee_TravelBookin.Tests.MockData;
using Employee_TravelBooking.Application.Features.Admin.Queries.GetAllManagers;
using Employee_TravelBooking.Application.Features.Employee.Commands.CreateEmployee;
using Employee_TravelBooking.Application.Features.Employee.Commands.DeleteEmployee;
using EmployeeTravelBooking.Api.Controllers;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;


namespace Employee_TravelBookin.Tests.Systems.Controllers
{
    public class AdminControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly AdminController _controller;
        public AdminControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _controller = new AdminController(_mediatorMock.Object);
        }
        [Fact]
        public async Task getAllManagers_ReturnOk200()
        {
            //ARRANGE
            //var mediator = new Mock<IMediator>();
            var sampleData = AdminControllerMockData.getSampleData();
            _mediatorMock.Setup(x => x.Send(It.IsAny<GetAllManagersQuery>(), default)).ReturnsAsync(sampleData);


            //ACT

            var result = await _controller.GetAllManagers();

            //ASSERT
            result.Should().BeOfType<OkObjectResult>();
            (result as OkObjectResult).StatusCode.Should().Be(200);
            var okResult = result as OkObjectResult;
            okResult.Value.Should().Be(sampleData);
        }

        [Fact]
        public async Task Post_ShouldReturnOkResult_WhenNewEmployeeIsCreated()
        {
            // Arrange
            var command = new CreateEmployeeCommand { Email = "gopi@gmail.com",FullName="GOPI M",DepartmentId=1 };


            // Mock response after creation
            _mediatorMock.Setup(x => x.Send(command, default)).ReturnsAsync(1);

            // Act
            var result = await _controller.Post(command);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            okResult.Value.Should().Be(1);
        }

        [Fact]
        public async Task Delete_ShouldReturnNoContent_WhenEmployeeIsDeleted()
        {
            // Arrange
            var adminId = 1;
            _mediatorMock.Setup(m => m.Send(It.IsAny<DeleteEmployeeCommand>(), default))
                .ReturnsAsync(Unit.Value);  // Return empty result

            // Act
            var result = await _controller.Delete(adminId);

            // Assert
            result.Should().BeOfType<NoContentResult>();
        }

    }
}
