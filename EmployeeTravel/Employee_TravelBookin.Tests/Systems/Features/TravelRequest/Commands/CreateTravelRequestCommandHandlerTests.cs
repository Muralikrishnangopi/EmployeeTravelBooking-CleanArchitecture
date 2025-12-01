using AutoMapper;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Features.TravelRequest.Commands.CreateTravelRequest;
using Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetAllTravelRequest;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBookin.Tests.Systems.Features.TravelRequest.Commands
{
    public class CreateTravelRequestCommandHandlerTests
    {
        private readonly Mock<IMapper> mockMapper;
        private readonly Mock<ITravelRequestRepository> mockTravelRequestRepository;
        private readonly Mock<IEmployeeRepository> mockEmployeeRepository;
        public CreateTravelRequestCommandHandlerTests()
        {
            mockMapper = new Mock<IMapper>();
            mockTravelRequestRepository = new Mock<ITravelRequestRepository>();
            mockEmployeeRepository= new Mock<IEmployeeRepository>();
        }

        [Fact]
        public async Task CreateTravelRequest_Success()
        {
            //ARRANGE

            var mockTravelRequest = new Employee_TravelBooking.Domain.TravelRequest() { Id = 1, EmployeeId = 1, StartDate = new DateOnly(2001, 2, 1), EndDate = new DateOnly(2002, 3, 2), TravelIn = "Domestic", TripType = "RoundTrip",Status="Pending" };
            var mockTravelRequestDto = new CreateTravelRequestCommand() {EmployeeId = 1, StartDate = new DateOnly(2001, 2, 1), EndDate = new DateOnly(2002, 3, 2), TravelIn = "Domestic", TripType = "RoundTrip",Status="Pending" };
            var mockEmployee = new Employee_TravelBooking.Domain.Employee() { Id = 1, Email = "mkmurali2019@gmail.com", FullName = "Muralikrishnan M", Role = "Manager", DepartmentId = 1,ManagerId=2 };

            mockTravelRequestRepository.Setup(x => x.CreateAsync(It.IsAny<Employee_TravelBooking.Domain.TravelRequest>())).Returns(Task.CompletedTask);
            mockEmployeeRepository.Setup(x=>x.GetByIdAsync(It.IsAny<int>())).ReturnsAsync(mockEmployee);
            mockMapper.Setup(x => x.Map<Employee_TravelBooking.Domain.TravelRequest>(mockTravelRequestDto)).Returns(mockTravelRequest);
            var handler = new CreateTravelRequestCommandHandler(mockMapper.Object, mockTravelRequestRepository.Object,mockEmployeeRepository.Object);

            //ACT

            var result = await handler.Handle(mockTravelRequestDto, CancellationToken.None);

            //ASSERT

            Assert.NotNull(result);
            mockTravelRequestRepository.Verify(x => x.CreateAsync(It.IsAny<Employee_TravelBooking.Domain.TravelRequest>()),Times.Once);
            mockEmployeeRepository.Verify(x => x.GetByIdAsync(It.IsAny<int>()),Times.Once);
            mockMapper.Verify(x => x.Map<Employee_TravelBooking.Domain.TravelRequest>(mockTravelRequestDto),Times.Once);
        }
    }
}
