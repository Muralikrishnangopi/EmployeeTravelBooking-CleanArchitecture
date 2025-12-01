using AutoMapper;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetAllTravelRequest;
using Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetAllTravelRequestForEmployee;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBookin.Tests.Systems.Features.TravelRequest.Queries
{
    public class GetAllTravelRequestForEmployeeQueryHandlerTests
    {
        private readonly Mock<IMapper> mockMapper;
        private readonly Mock<ITravelRequestRepository> mockTravelRequestRepository;
        public GetAllTravelRequestForEmployeeQueryHandlerTests()
        {
            mockMapper = new Mock<IMapper>();
            mockTravelRequestRepository = new Mock<ITravelRequestRepository>();
        }

        [Fact]
        public async Task GetAllTravelRequestSHouldSuccess()
        {
            //ARRANGE

            var mockTravelRequest = new List<Employee_TravelBooking.Domain.TravelRequest>() { new Employee_TravelBooking.Domain.TravelRequest() { Id = 1, EmployeeId = 1, StartDate = new DateOnly(2001, 2, 1), EndDate = new DateOnly(2002, 3, 2), TravelIn = "Domestic", TripType = "RoundTrip" } };
            var mockTravelRequestDto = new List<TravelRequestDto>() { new TravelRequestDto() { Id = 1, EmployeeId = 1, StartDate = new DateOnly(2001, 2, 1), EndDate = new DateOnly(2002, 3, 2), TravelIn = "Domestic", TripType = "RoundTrip" } };
            mockTravelRequestRepository.Setup(x => x.GetTravelRequestsByEmployeeIdAsync(It.IsAny<int>())).ReturnsAsync(mockTravelRequest);
            mockMapper.Setup(x => x.Map<List<TravelRequestDto>>(mockTravelRequest)).Returns(mockTravelRequestDto);
            var handler = new GetAllTravelRequestForEmployeeQueryHandler(mockMapper.Object, mockTravelRequestRepository.Object);

            //ACT

            var result = await handler.Handle(new GetAllTravelRequestForEmployeeQuery(), CancellationToken.None);

            //ASSERT
            Assert.NotNull(result);
            Assert.IsType<List<TravelRequestDto>>(result);
            mockTravelRequestRepository.Verify(x => x.GetTravelRequestsByEmployeeIdAsync(It.IsAny<int>()), Times.Once);
            mockMapper.Verify(x => x.Map<List<TravelRequestDto>>(mockTravelRequest), Times.Once);

        }
    }
}
