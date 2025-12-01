using AutoMapper;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetAllTravelRequest;
using Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetSingleTravelRequest;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBookin.Tests.Systems.Features.TravelRequest.Queries
{
    public class GetSingleTravelRequestQueryHandlerTests
    {
        private readonly Mock<ITravelRequestRepository> mockTravelRequestRepository;
        private readonly Mock<IMapper> mockMapper;
        public GetSingleTravelRequestQueryHandlerTests()
        {
            mockTravelRequestRepository = new Mock<ITravelRequestRepository>();
            mockMapper = new Mock<IMapper>();
        }

        [Fact]
        public async Task GetSingleTravelRequest_Success()
        {
            //ARRANGE

            var mockTravelRequest = new Employee_TravelBooking.Domain.TravelRequest() { Id = 1, EmployeeId = 1, StartDate = new DateOnly(2001, 2, 1), EndDate = new DateOnly(2002, 3, 2), TravelIn = "Domestic", TripType = "RoundTrip" };
            var mockTravelRequestDto =new TravelRequestDto() { Id = 1, EmployeeId = 1, StartDate = new DateOnly(2001, 2, 1), EndDate = new DateOnly(2002, 3, 2), TravelIn = "Domestic", TripType = "RoundTrip" };
            mockTravelRequestRepository.Setup(x => x.GetByIdAsync(It.IsAny<int>())).ReturnsAsync(mockTravelRequest);
            mockMapper.Setup(x => x.Map<TravelRequestDto>(mockTravelRequest)).Returns(mockTravelRequestDto);
            var handler=new GetSingleTravelRequestQueryHandler(mockTravelRequestRepository.Object,mockMapper.Object);

            //ACT

            var result = await handler.Handle(new GetSingleTravelRequestQuery(), CancellationToken.None);

            //ASSERT

            Assert.NotNull(result);
            Assert.IsType<TravelRequestDto>(result);
            mockTravelRequestRepository.Verify(x => x.GetByIdAsync(It.IsAny<int>()),Times.Once);
            mockMapper.Verify(x => x.Map<TravelRequestDto>(mockTravelRequest),Times.Once);

        }
    }
}
