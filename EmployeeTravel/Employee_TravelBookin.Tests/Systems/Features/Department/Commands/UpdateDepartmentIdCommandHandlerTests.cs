using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Features.Department.Commands.UpdateDepartmentId;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBookin.Tests.Systems.Features.Department.Commands
{
    public class UpdateDepartmentIdCommandHandlerTests
    {
        private readonly Mock<IDepartmentRepository> mockDepartmentRepository;
        public UpdateDepartmentIdCommandHandlerTests()
        {
            mockDepartmentRepository = new Mock<IDepartmentRepository>();
        }

        [Fact]
        public async Task updateDepartmentIdcommandTests()
        {
            //ARRANGE

            var mockData=new UpdateDepartmentIdCommand() { NewDepartmentId=1,OldDepartmentId=2 };
            mockDepartmentRepository.Setup(x=>x.updateDepartmentForEmployees(It.IsAny<int>(),It.IsAny<int>())).ReturnsAsync(true);
            var handler=new UpdateDepartmentIdCommandHandler(mockDepartmentRepository.Object);

            //ACT

            await handler.Handle(mockData,CancellationToken.None);

            //ASSERT

            mockDepartmentRepository.Verify(x => x.updateDepartmentForEmployees(It.IsAny<int>(), It.IsAny<int>()), Times.Once);
        }
    }
}
