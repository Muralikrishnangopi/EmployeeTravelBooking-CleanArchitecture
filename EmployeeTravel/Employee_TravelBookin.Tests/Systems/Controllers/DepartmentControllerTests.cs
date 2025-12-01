using Employee_TravelBookin.Tests.MockData;
using Employee_TravelBooking.Application.Features.Department.Commands.CreateDepartment;
using Employee_TravelBooking.Application.Features.Department.Commands.DeleteDepartment;
using Employee_TravelBooking.Application.Features.Department.Commands.UpdateDepartment;
using Employee_TravelBooking.Application.Features.Department.Queries.GetAllDepartment;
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
    public class DepartmentControllerTests
    {
        private readonly Mock<IMediator> mockMediator;
        private readonly DepartmentController _controller;
        public DepartmentControllerTests()
        {
            mockMediator = new Mock<IMediator>();
            _controller = new DepartmentController(mockMediator.Object);
        }

        [Fact]
        public async Task getAllDept_shouldReturn200()
        {
            //ARRANGE
            var Mockresult = DepartmentControllerMockData.getAllDeptMockData();
            mockMediator.Setup(x => x.Send(It.IsAny<GetAllDeptQuery>(), default)).ReturnsAsync(Mockresult);

            //ACT

            var result =await  _controller.get();

            //ASSERT

            var okresult=result.Should().BeOfType<OkObjectResult>().Which;
            okresult.Value.Should().BeEquivalentTo(Mockresult);
        }

        [Fact]
        public async Task createDept_Shouldreturn200()
        {
            //ARRANGE
            var mockDeptData=DepartmentControllerMockData.createDeptMockData();
            mockMediator.Setup(x => x.Send(It.IsAny<CreateDepartmentCommand>(), default)).ReturnsAsync(Unit.Value);

            //ACT
            var result=await _controller.create(mockDeptData);

            //ASSERT
            var okResult = result.Should().BeOfType<OkObjectResult>().Which;
            okResult.Value.Should().BeEquivalentTo(new { message = "Department Created Successfully" }); // Assuming this is the success message
        }

        [Fact]
        public async Task updateDept_ShouldReturnNoContent_WhenDepartmentIsUpdated()
        {
            // ARRANGE
            var updateCommand = new UpdateDepartmentCommand { Id = 1, Name = "Updated Department" };
            mockMediator.Setup(x => x.Send(It.IsAny<UpdateDepartmentCommand>(), default)).ReturnsAsync(Unit.Value);

            // ACT
            var result = await _controller.update(1, updateCommand);

            // ASSERT
            result.Should().BeOfType<NoContentResult>();  // Ensures NoContentResult is returned for successful update
        }

        [Fact]
        public async Task updateDept_ShouldReturnBadRequest_WhenIdsDoNotMatch()
        {
            // ARRANGE
            var updateCommand = new UpdateDepartmentCommand { Id = 2, Name = "Updated Department" };

            // ACT
            var result = await _controller.update(1, updateCommand);

            // ASSERT
            result.Should().BeOfType<BadRequestResult>();  // Ensures BadRequestResult is returned when IDs don't match
        }

        [Fact]
        public async Task deleteDept_ShouldReturnNoContent_WhenDepartmentIsDeleted()
        {
            // ARRANGE
            var deleteCommand = new DeleteDepartmentCommand { Id = 1 };
            mockMediator.Setup(x => x.Send(It.IsAny<DeleteDepartmentCommand>(), default)).ReturnsAsync(Unit.Value);

            // ACT
            var result = await _controller.delete(1);

            // ASSERT
            result.Should().BeOfType<NoContentResult>();  // Ensures NoContentResult is returned for successful deletion
        }

    }
}
