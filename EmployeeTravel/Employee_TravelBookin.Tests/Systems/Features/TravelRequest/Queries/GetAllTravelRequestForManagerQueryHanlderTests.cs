using AutoMapper;
using Employee_TravelBookin.Tests.MockData;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetAllTravelRequest;
using Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetAllTravelRequestForManager;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBookin.Tests.Systems.Features.TravelRequest.Queries
{
    public class GetAllTravelRequestForManagerQueryHanlderTests
    {
        private readonly Mock<ITravelRequestRepository> mockTravelRequestRepository;
        public GetAllTravelRequestForManagerQueryHanlderTests()
        {
            mockTravelRequestRepository = new Mock<ITravelRequestRepository>();
        }

        [Fact]
        public async Task GetAllTravelRequestForManager_Success()
        {
            //ARRANGE

            var mockTravelRequest = new List<Employee_TravelBooking.Domain.TravelRequest>() { new Employee_TravelBooking.Domain.TravelRequest() { Id = 1, EmployeeId = 1, StartDate = new DateOnly(2001, 2, 1), EndDate = new DateOnly(2002, 3, 2), TravelIn = "Domestic", TripType = "RoundTrip", Employee = new Employee_TravelBooking.Domain.Employee { FullName = "John Doe" } } };
            var mockTravelRequestDto = TravelRequestControllerMockData.MockData();

            mockTravelRequestRepository.Setup(x => x.GetTravelRequestByManagerIdAsync(It.IsAny<int>())).ReturnsAsync(mockTravelRequest);
            var handler = new GetAllTravelRequestForManagerQueryHanlder(mockTravelRequestRepository.Object);

            //ACT

            var result = await handler.Handle(new GetAllTravelRequestForManagerQuery(), CancellationToken.None);

            //ASSERT

            Assert.NotNull(result);
            Assert.IsType<List<TravelRequestForManagerDto>>(result);
            mockTravelRequestRepository.Verify(x => x.GetTravelRequestByManagerIdAsync(It.IsAny<int>()), Times.Once);

        }
    }
}
