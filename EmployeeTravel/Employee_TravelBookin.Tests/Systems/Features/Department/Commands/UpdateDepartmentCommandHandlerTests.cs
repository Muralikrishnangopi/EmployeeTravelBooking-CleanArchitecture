using AutoMapper;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Features.Department.Commands.UpdateDepartment;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBookin.Tests.Systems.Features.Department.Commands
{
    public class UpdateDepartmentCommandHandlerTests
    {
        private readonly Mock<IMapper> mockMapper;
        private readonly Mock<IDepartmentRepository> mockDepartmentRepository;

        public UpdateDepartmentCommandHandlerTests()
        {
            mockMapper = new Mock<IMapper>();
            mockDepartmentRepository = new Mock<IDepartmentRepository>();
        }

        [Fact]
        public async Task UpdateDepartmentCommandTest()
        {
            //ARRANGE

            var mockUpdatecommand=new UpdateDepartmentCommand() { Id = 1 ,Name="HR"};
            var mockDepartment = new Employee_TravelBooking.Domain.Department() { Id = 1, Name = "HR" };
            mockDepartmentRepository.Setup(x=>x.UpdateAsync(It.IsAny<Employee_TravelBooking.Domain.Department>())).Returns(Task.CompletedTask);
            mockMapper.Setup(x => x.Map<Employee_TravelBooking.Domain.Department>(mockUpdatecommand)).Returns(mockDepartment);
            var handler=new UpdateDepartmentCommandHandler(mockMapper.Object,mockDepartmentRepository.Object);

            //ACT

            await handler.Handle(new UpdateDepartmentCommand(), CancellationToken.None);

            //ASSERT

            mockDepartmentRepository.Verify(x=>x.UpdateAsync(It.IsAny<Employee_TravelBooking.Domain.Department>()),Times.Once);
            Assert.Equal(mockDepartment.Name,mockUpdatecommand.Name);
        }
    }
}
