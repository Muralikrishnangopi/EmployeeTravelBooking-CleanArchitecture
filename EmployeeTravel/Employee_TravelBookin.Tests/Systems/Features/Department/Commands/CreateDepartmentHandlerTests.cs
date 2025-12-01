using AutoMapper;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Features.Department.Commands.CreateDepartment;
using Employee_TravelBooking.Domain;
using MediatR;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBookin.Tests.Systems.Features.Department.Commands
{
    public class CreateDepartmentHandlerTests
    {
        private readonly Mock<IMapper> mockMapper;  
        private readonly Mock<IDepartmentRepository> mockDepartmentRepository;
        public CreateDepartmentHandlerTests() 
        {
            mockMapper = new Mock<IMapper>();
            mockDepartmentRepository=new Mock<IDepartmentRepository>();
        }

        [Fact]
        public async Task CreateDepartmentSuccess()
        {
            //ARRANGE

            var mockDepartmentQuery = new CreateDepartmentCommand() { Name = "CEO OFFICE" };
            var mockDepartment =new  Employee_TravelBooking.Domain.Department(){Name= "CEO OFFICE" };
            mockDepartmentRepository.Setup(x => x.checkDepartmentExists(It.IsAny<string>())).ReturnsAsync(false);
            mockDepartmentRepository.Setup(x=>x.CreateAsync(It.IsAny<Employee_TravelBooking.Domain.Department>())).Returns(Task.CompletedTask);
            mockMapper.Setup(m => m.Map<Employee_TravelBooking.Domain.Department>(mockDepartmentQuery)).Returns(mockDepartment);
            var handler = new CreateDepartmentCommandHandler(mockDepartmentRepository.Object,mockMapper.Object);

            //ACT

            var result =await handler.Handle(new CreateDepartmentCommand(), CancellationToken.None);

            //ASSERT

            mockDepartmentRepository.Verify(x=>x.CreateAsync(It.IsAny<Employee_TravelBooking.Domain.Department>()), Times.Once());
            Assert.NotNull(result);
            Assert.Equal(mockDepartmentQuery.Name,mockDepartment.Name);
        }


        [Fact]
        public async Task CreateDepartmentFailure()
        {
            //ARRANGE

            var mockDepartmentQuery = new CreateDepartmentCommand() { Name = "CEO OFFICE" };
            var mockDepartment = new Employee_TravelBooking.Domain.Department() { Name = "CEO OFFICE" };
            mockDepartmentRepository.Setup(x => x.checkDepartmentExists(It.IsAny<string>())).ReturnsAsync(true);
            mockDepartmentRepository.Setup(x => x.CreateAsync(It.IsAny<Employee_TravelBooking.Domain.Department>())).Returns(Unit.Task);
            mockMapper.Setup(m => m.Map<Employee_TravelBooking.Domain.Department>(mockDepartmentQuery)).Returns(mockDepartment);
            var handler = new CreateDepartmentCommandHandler(mockDepartmentRepository.Object, mockMapper.Object);

            //ACT &&  //ASSERT

            var exception = await Assert.ThrowsAsync<Exception>(() => handler.Handle(mockDepartmentQuery, CancellationToken.None));
            Assert.Equal("Department Already exists!!!", exception.Message);
          

            mockDepartmentRepository.Verify(x => x.CreateAsync(It.IsAny<Employee_TravelBooking.Domain.Department>()), Times.Never);
        }
    }
}
