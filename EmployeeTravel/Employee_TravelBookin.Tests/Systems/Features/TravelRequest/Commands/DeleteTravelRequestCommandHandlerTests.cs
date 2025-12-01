using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Exceptions;
using Employee_TravelBooking.Application.Features.TravelRequest.Commands.DeleteTravelRequest;
using MediatR;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBookin.Tests.Systems.Features.TravelRequest.Commands
{
    public class DeleteTravelRequestCommandHandlerTests
    {

        private readonly Mock<ITravelRequestRepository> _mockTravelRequestRepository;
        private readonly DeleteTravelRequestCommandHandler _handler;

        public DeleteTravelRequestCommandHandlerTests()
        {
            _mockTravelRequestRepository = new Mock<ITravelRequestRepository>();
            _handler = new DeleteTravelRequestCommandHandler(_mockTravelRequestRepository.Object);
        }

        [Fact]
        public async Task Handle_ShouldDeleteTravelRequest_WhenTravelRequestExists()
        {
            // Arrange

            var mockTravelRequest = new Employee_TravelBooking.Domain.TravelRequest
            {
                Id = 1,
                EmployeeId = 1,
                StartDate = new DateOnly(2022, 6, 1),
                EndDate = new DateOnly(2022, 6, 10),
                TravelIn = "International",
                TripType = "OneWay",
            };

            // Setup mock repository to return a valid travel request
            _mockTravelRequestRepository.Setup(x => x.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync(mockTravelRequest);
            _mockTravelRequestRepository.Setup(x => x.DeleteAsync(It.IsAny<Employee_TravelBooking.Domain.TravelRequest>())).Returns(Task.CompletedTask);

            // Act
            var result = await _handler.Handle(new DeleteTravelRequestCommand(), CancellationToken.None);

            // Assert
            Assert.Equal(Unit.Value, result);  // Ensure Unit.Value is returned
            _mockTravelRequestRepository.Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
                
            _mockTravelRequestRepository.Verify(x => x.DeleteAsync(mockTravelRequest), Times.Once);  // Verify that DeleteAsync was called once
        }

        [Fact]
        public async Task Handle_ShouldThrowNotFoundException_WhenTravelRequestDoesNotExist()
        {
            // Arrange

            // Setup mock repository to return null for the travel request
            _mockTravelRequestRepository.Setup(x => x.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync((Employee_TravelBooking.Domain.TravelRequest)null);

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _handler.Handle(new DeleteTravelRequestCommand(), CancellationToken.None));
        }
    }
}
