using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetNonPendingList;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBookin.Tests.Systems.Features.TravelRequest.Queries
{
    public class GetNonPendingListQueryHandlerTests
    {
        private readonly Mock<ITravelRequestRepository> mockTravelRequestRepository;

        public GetNonPendingListQueryHandlerTests()
        {
            mockTravelRequestRepository = new Mock<ITravelRequestRepository>();

        }

        [Fact]
        public async Task GetNonPendingListReturn_Success()
        {
            //ARRANGE

            var mockTravelRequest = new List<Employee_TravelBooking.Domain.TravelRequest>() { new Employee_TravelBooking.Domain.TravelRequest() { Id = 1, EmployeeId = 1, StartDate = new DateOnly(2001, 2, 1), EndDate = new DateOnly(2002, 3, 2), TravelIn = "Domestic", TripType = "RoundTrip", Employee = new Employee_TravelBooking.Domain.Employee { FullName = "John Doe" } } };
            mockTravelRequestRepository.Setup(x => x.GetNonPendingRequestForManager(It.IsAny<int>())).ReturnsAsync(mockTravelRequest);
            var handler = new GetNonPendingListQueryHandler(mockTravelRequestRepository.Object);

            //ACT

            var result = await handler.Handle(new GetNonPendingListQuery(), CancellationToken.None);

            //ASSERT
            Assert.NotNull(result);
            Assert.IsType<List<NonPendingListDto>>(result);
            mockTravelRequestRepository.Verify(x => x.GetNonPendingRequestForManager(It.IsAny<int>()), Times.Once);

        }
    }
}
