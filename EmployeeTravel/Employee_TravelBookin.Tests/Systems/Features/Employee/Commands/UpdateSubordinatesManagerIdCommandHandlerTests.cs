using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Features.Employee.Commands.UpdateSubordinatesManagerId;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBookin.Tests.Systems.Features.Employee.Commands
{
    public class UpdateSubordinatesManagerIdCommandHandlerTests
    {
        private readonly Mock<IEmployeeRepository> mockEmployeeRepository;
        public UpdateSubordinatesManagerIdCommandHandlerTests()
        {
            mockEmployeeRepository = new Mock<IEmployeeRepository>();
        }

        [Fact]
        public async Task UpdateSubordinatesId_Success()
        {
            //ARRANGE

            var mockUpdateSubordinates = new UpdateSubordinatesManagerIdCommand { NewManagerId = 1, OldManagerId = 2 };
            mockEmployeeRepository.Setup(x => x.UpdateSubordinates(It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(true);
            var handler=new UpdateSubordinatesManagerIdCommandHandler(mockEmployeeRepository.Object);

            //ACT

            var result = await handler.Handle(mockUpdateSubordinates, CancellationToken.None);

            //ASSERT
            Assert.NotNull(result);
            mockEmployeeRepository.Verify(x => x.UpdateSubordinates(It.IsAny<int>(), It.IsAny<int>()), Times.Once);
        }
    }
}
