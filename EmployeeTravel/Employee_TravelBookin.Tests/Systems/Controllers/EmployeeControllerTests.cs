using Employee_TravelBookin.Tests.MockData;
using Employee_TravelBooking.Application.Features.Department.Queries.GetAllDepartment;
using Employee_TravelBooking.Application.Features.Employee.Commands.CreateEmployee;
using Employee_TravelBooking.Application.Features.Employee.Commands.UpdateEmployee;
using Employee_TravelBooking.Application.Features.Employee.Commands.UpdateSubordinatesManagerId;
using Employee_TravelBooking.Application.Features.Employee.Queries.GetAllEmployee;
using Employee_TravelBooking.Application.Features.Employee.Queries.GetAllEmployeesForManager;
using Employee_TravelBooking.Application.Features.Employee.Queries.GetEmployee;
using EmployeeTravelBooking.Api.Controllers;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBookin.Tests.Systems.Controllers
{
    public class EmployeeControllerTests
    {
        private readonly Mock<IMediator> _mockMediator;
        private readonly EmployeeController employeeController;
        public EmployeeControllerTests()
        {
            _mockMediator = new Mock<IMediator>();
            employeeController=new EmployeeController( _mockMediator.Object );  
        }

        [Fact]
        public async Task GetAllEmployees_ShouldReturn200()
        {
            //ARRANGE
            var MockData=EmployeeControllerMockData.getMockData();

            _mockMediator.Setup(x => x.Send(It.IsAny<GetEmployeesQuery>(), default)).ReturnsAsync(MockData);

            //ACT

            var result =await employeeController.getAllEmployees();

            //ASSERT

            var actionResult = Assert.IsType<OkObjectResult>(result);  // Verify it's an OkObjectResult (200)
            Assert.IsType<List<EmployeeDto>>(actionResult.Value);  // Verify the returned value is a List<EmployeeDto>

            _mockMediator.Verify(x=>x.Send(It.IsAny<GetEmployeesQuery>(),default), Times.Once());


            //2nd Way

            //var data=result.Should().BeOfType<OkObjectResult>().Which;
            //data.Value.Should().BeEquivalentTo(MockData);

        }

        [Fact]
        public async Task GetSingleEmployee_ShouldReturn200()
        {
            //ARRANGE
            var mock=EmployeeControllerMockData.getMockData2(1);
            _mockMediator.Setup(x => x.Send(It.IsAny<GetEmployeeQuery>(), default)).ReturnsAsync(mock);

            //ACT

            var result =await employeeController.Get(1);

            //ASSERT    

            var data=Assert.IsType<OkObjectResult>(result);
            var value=Assert.IsType<EmployeeDto>(data.Value);
            Assert.Equal((EmployeeDto)value, mock);
            Assert.Equal(value.Id, mock.Id);
            _mockMediator.Verify(x=>x.Send(It.IsAny<GetEmployeeQuery>(),default), Times.Once());

        }

        [Fact]
        public async Task UpdateEmployeeShouldReturn204()
        {
            //ARRANGE
            var mock = new UpdateEmployeeCommand() {Id=1, Email = "mkmurali2019@gmail.com", FullName = "Muralikrishnan M", Role = "Manager", DepartmentId = 1 };
            _mockMediator.Setup(x=>x.Send(It.IsAny<UpdateEmployeeCommand>(),default)).ReturnsAsync(Unit.Value);

            //ACT

            var result =await employeeController.Put(mock.Id,mock);

            //ASSERT

            var data=Assert.IsType<NoContentResult>(result);
            Assert.Equal(204, data.StatusCode);
            _mockMediator.Verify(x => x.Send(It.IsAny<UpdateEmployeeCommand>(), default), Times.Once());
        }

        [Fact]
        public async Task UpdateEmployee_ShouldReturnBadRequest_WhenIdsDoNotMatch()
        {
            // ARRANGE
            var mock = new UpdateEmployeeCommand()
            {
                Id = 1,
                Email = "mkmurali2019@gmail.com",
                FullName = "Muralikrishnan M",
                Role = "Manager",
                DepartmentId = 1
            };

            // ACT
            var result = await employeeController.Put(2, mock);  // ID in the URL is 2, but the mock command has ID 1

            // ASSERT
            var data = Assert.IsType<BadRequestObjectResult>(result);  // Assert that the result is BadRequestObjectResult (HTTP 400)
            Assert.Equal(400, data.StatusCode);  // Ensure the status code is 400

            // Verify that the Send method was NOT called
            _mockMediator.Verify(x => x.Send(It.IsAny<UpdateEmployeeCommand>(), default), Times.Never());
        }

        [Fact]
        public async Task GetSubordinate_ShouldReturn200()
        {
            //ARRANGE

            var mockData=EmployeeControllerMockData.getMockData();
            _mockMediator.Setup(x=>x.Send(It.IsAny<GetAllEmployeesForManagerQuery>(),default)).ReturnsAsync(mockData);

            //ACT

            var result = await employeeController.getAction(2);

            //ASSERT

            var data = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<EmployeeDto>>(data.Value);
            Assert.Equal(200, data.StatusCode);

            _mockMediator.Verify(x=>x.Send(It.IsAny<GetAllEmployeesForManagerQuery>(),default),Times.Once);
        }

        [Fact]
        public async Task UpdateSubordinates_ShouldReturnOk_WhenUpdateIsSuccessful()
        {
            // ARRANGE
            var updateSubordinate = new UpdateSubordinatesManagerIdCommand
            {
                // Populate with appropriate properties
                OldManagerId = 1,
                NewManagerId = 2
            };

            // Mocking the mediator to return true, indicating success
            _mockMediator.Setup(m => m.Send(It.IsAny<UpdateSubordinatesManagerIdCommand>(), default))
                         .ReturnsAsync(true);

            // ACT
            var result = await employeeController.updateSubordinates(updateSubordinate);

            // ASSERT
            var okResult = Assert.IsType<OkObjectResult>(result);  // Assert that the result is OkObjectResult
            Assert.Equal(200, okResult.StatusCode);  // Ensure status code is 200 (OK)

            // Verify that the Send method was called exactly once
            _mockMediator.Verify(m => m.Send(It.IsAny<UpdateSubordinatesManagerIdCommand>(), default), Times.Once());
        }

        [Fact]
        public async Task UpdateSubordinates_ShouldReturnBadRequest_WhenUpdateFails()
        {
            // ARRANGE
            var updateSubordinate = new UpdateSubordinatesManagerIdCommand
            {
                // Populate with appropriate properties
                OldManagerId = 1,
                NewManagerId = 2
            };

            // Mocking the mediator to return false, indicating failure
            _mockMediator.Setup(m => m.Send(It.IsAny<UpdateSubordinatesManagerIdCommand>(), default))
                         .ReturnsAsync(false);

            // ACT
            var result = await employeeController.updateSubordinates(updateSubordinate);

            // ASSERT
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);  // Assert that the result is BadRequestObjectResult
            Assert.Equal(400, badRequestResult.StatusCode);  // Ensure status code is 400 (Bad Request)

            // Verify that the Send method was called exactly once
            _mockMediator.Verify(m => m.Send(It.IsAny<UpdateSubordinatesManagerIdCommand>(), default), Times.Once());
        }
    }
}
