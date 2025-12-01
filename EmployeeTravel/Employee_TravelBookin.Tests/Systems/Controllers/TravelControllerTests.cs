using Employee_TravelBookin.Tests.MockData;
using Employee_TravelBooking.Application.Features.TravelRequest.Commands.CreateTravelRequest;
using Employee_TravelBooking.Application.Features.TravelRequest.Commands.DeleteTravelRequest;
using Employee_TravelBooking.Application.Features.TravelRequest.Commands.UpdateTravelRequest;
using Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetAllTravelRequest;
using Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetAllTravelRequestForEmployee;
using Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetAllTravelRequestForManager;
using Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetNonPendingList;
using Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetSingleTravelRequest;
using EmployeeTravelBooking.Api.Controllers;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBookin.Tests.Systems.Controllers
{
    public class TravelControllerTests
    {
        private readonly Mock<IMediator> mockiator;
        private readonly TravelRequestController travelRequestController;
        public TravelControllerTests()
        {
            mockiator = new Mock<IMediator>();
            travelRequestController=new TravelRequestController(mockiator.Object);
        }

        public async Task GetByManagerId_shouldReturn200()
        {
            //ARRANGE

            var mockData=TravelRequestControllerMockData.MockData();
            mockiator.Setup(x=>x.Send(It.IsAny<GetAllTravelRequestForManagerQuery>(),default)).ReturnsAsync(mockData);

            //ACT

            var result= await travelRequestController.get(1);

            //ASSERT

            var okResult=Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<TravelRequestForManagerDto>>(okResult.Value);
            mockiator.Verify(x=>x.Send(It.IsAny<GetAllTravelRequestForManagerQuery>(),default),Times.Once());
        }

        [Fact]
        public async Task GetEmployeeTravelRequest_ShouldReturnOk_WhenDataFound()
        {
            // ARRANGE
            var mockData = new List<TravelRequestDto> { new TravelRequestDto { Id = 1,  Origin = "CHN", StartDate = new System.DateOnly(2023, 1, 1), EndDate = new System.DateOnly(2023, 1, 5), TravelIn = "Domestic", Destination = "HYD" } };
            mockiator.Setup(m => m.Send(It.IsAny<GetAllTravelRequestForEmployeeQuery>(), default)).ReturnsAsync(mockData);

            // ACT
            var result = await travelRequestController.getEmployeeTravelRequest(1);

            // ASSERT
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode);
            var returnValue = Assert.IsType<List<TravelRequestDto>>(okResult.Value);
            Assert.NotEmpty(returnValue);
        }

       
        // Test for GetById (Get a specific travel request)
        [Fact]
        public async Task GetById_ShouldReturnOk_WhenDataFound()
        {
            // ARRANGE
            var mockData = new TravelRequestDto { Id = 1, Origin = "CHN", StartDate = new System.DateOnly(2023, 1, 1), EndDate = new System.DateOnly(2023, 1, 5), TravelIn = "Domestic", Destination = "HYD" };
            mockiator.Setup(m => m.Send(It.IsAny<GetSingleTravelRequestQuery>(), default)).ReturnsAsync(mockData);

            // ACT
            var result = await travelRequestController.GetById(1);

            // ASSERT
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode);
            var returnValue = Assert.IsType<TravelRequestDto>(okResult.Value);
            Assert.Equal(1, returnValue.Id);
        }

        // Test for CreateTravelRequest (Create a new travel request)
        [Fact]
        public async Task Create_ShouldReturnOk_WhenTravelRequestCreated()
        {
            // ARRANGE
            var command = new CreateTravelRequestCommand { Origin = "CHN", Destination = "HYD", StartDate = new System.DateOnly(2023, 1, 1), EndDate = new System.DateOnly(2023, 1, 5), TravelIn = "Domestic" };
            mockiator.Setup(m => m.Send(It.IsAny<CreateTravelRequestCommand>(), default)).ReturnsAsync(1);

            // ACT
            var result = await travelRequestController.create(command);

            // ASSERT
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode);
        }

        // Test for UpdateTravelStatus (Update travel request)
        [Fact]
        public async Task Update_ShouldReturnNoContent_WhenTravelRequestUpdated()
        {
            // ARRANGE
            var command = new UpdateTravelRequestCommand { TravelId = 1, status = "Approved" };
            mockiator.Setup(m => m.Send(It.IsAny<UpdateTravelRequestCommand>(), default)).ReturnsAsync(1);

            // ACT
            var result = await travelRequestController.update(1, command);

            // ASSERT
            var noContentResult = Assert.IsType<NoContentResult>(result);
            Assert.Equal(204, noContentResult.StatusCode);
        }

        [Fact]
        public async Task Update_ShouldReturnBadRequest_WhenIdsDoNotMatch()
        {
            // ARRANGE
            var command = new UpdateTravelRequestCommand { TravelId = 2, status = "Approved" }; // Id 2 doesn't match
            mockiator.Setup(m => m.Send(It.IsAny<UpdateTravelRequestCommand>(), default)).ReturnsAsync(1);

            // ACT
            var result = await travelRequestController.update(1, command);  // Id is 1

            // ASSERT
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(400, badRequestResult.StatusCode);
        }

        // Test for DeleteTravelRequest (Delete a travel request)
        [Fact]
        public async Task Delete_ShouldReturnNoContent_WhenTravelRequestDeleted()
        {
            // ARRANGE
            mockiator.Setup(m => m.Send(It.IsAny<DeleteTravelRequestCommand>(), default)).ReturnsAsync(Unit.Value);

            // ACT
            var result = await travelRequestController.delete(1);

            // ASSERT
            var noContentResult = Assert.IsType<NoContentResult>(result);
            Assert.Equal(204, noContentResult.StatusCode);
        }

        // Test for GetNonPendingList (Get non-pending travel requests)
        [Fact]
        public async Task GetNonPendingList_ShouldReturnOk_WhenDataFound()
        {
            // ARRANGE
            var mockData = new List<NonPendingListDto> { new NonPendingListDto { Id = 1, Origin = "CHN", StartDate = new System.DateOnly(2023, 1, 1), EndDate = new System.DateOnly(2023, 1, 5), TravelIn = "Domestic", Destination = "HYD" } };
            mockiator.Setup(m => m.Send(It.IsAny<GetNonPendingListQuery>(), default)).ReturnsAsync(mockData);

            // ACT
            var result = await travelRequestController.GetNonPendingList(1);

            // ASSERT
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode);
            var returnValue = Assert.IsType<List<NonPendingListDto>>(okResult.Value);
            Assert.NotEmpty(returnValue);
        }

        [Fact]
        public async Task GetNonPendingList_ShouldReturnNotFound_WhenNoDataFound()
        {
            // ARRANGE
            mockiator.Setup(m => m.Send(It.IsAny<GetNonPendingListQuery>(), default)).ReturnsAsync(new List<NonPendingListDto>());

            // ACT
            var result = await travelRequestController.GetNonPendingList(1);

            // ASSERT
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal(404, notFoundResult.StatusCode);
            Assert.Equal("No travel details available", notFoundResult.Value);
        }
    }
}
