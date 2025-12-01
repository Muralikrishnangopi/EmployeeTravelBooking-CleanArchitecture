using AutoMapper;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Features.TravelRequest.Commands.UpdateTravelRequest;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBookin.Tests.Systems.Features.TravelRequest.Commands
{
    public class UpdateTravelRequestCommandHandlerTests
    {
        private readonly Mock<IMapper> mockMapper;
        private readonly Mock<ITravelRequestRepository> mockTravelRequestRepository;
        public UpdateTravelRequestCommandHandlerTests()
        {
            mockMapper = new Mock<IMapper>();
            mockTravelRequestRepository=new Mock<ITravelRequestRepository>();
        }

        [Fact]
        public async Task UpdateTravelRequest_Success()
        {
            //ARRANGE

            var mockTravelRequest = new Employee_TravelBooking.Domain.TravelRequest
            {
                Id = 1,
                EmployeeId = 1,
                StartDate = new DateOnly(2022, 6, 1),
                EndDate = new DateOnly(2022, 6, 10),
                TravelIn = "International",
                TripType = "OneWay",
            };
            mockTravelRequestRepository.Setup(x=>x.GetByIdAsync(It.IsAny<int>())).ReturnsAsync(mockTravelRequest);
            var handler = new UpdateTravelRequestCommandHandler(mockMapper.Object, mockTravelRequestRepository.Object);

            //ACT

            var result = await handler.Handle(new UpdateTravelRequestCommand(), CancellationToken.None);

            //ASSERT

            Assert.NotNull(result);
            mockTravelRequestRepository.Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
        }
    }
}
