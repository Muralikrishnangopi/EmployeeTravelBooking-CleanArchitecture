using AutoMapper;
using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Features.Department.Queries.GetAllDepartment;
using Employee_TravelBooking.Application.Features.Department.Queries.GetDepartment;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBookin.Tests.Systems.Features.Department.Queries
{
    public class GetDepartmentByIdHandlerTest
    {
        private readonly Mock<IMapper> mockMapper;
        private readonly Mock<IDepartmentRepository> mockDepartmentRepository;
        public GetDepartmentByIdHandlerTest()
        {
            mockMapper = new Mock<IMapper>();
            mockDepartmentRepository = new Mock<IDepartmentRepository>();
        }

        [Fact]
        public async Task GetDepartmentByIdTests()
        {
            //ARRANGE

            var mockDepartmentDto = new DepartmentDto() { Id = 1, Name = "CEO OFFICE" };
            var mockDepartment = new Employee_TravelBooking.Domain.Department() { Id = 1, Name = "CEO OFFICE" };
            mockDepartmentRepository.Setup(x => x.GetByIdAsync(It.IsAny<int>())).ReturnsAsync(mockDepartment);
            mockMapper.Setup(x=>x.Map<DepartmentDto>(mockDepartment)).Returns(mockDepartmentDto);
            var handle = new GetDepartmentQueryHandler(mockMapper.Object, mockDepartmentRepository.Object);

            //ACT

            var result =await handle.Handle(new GetDepartmentQuery(), CancellationToken.None);

            //ASSERT

            mockDepartmentRepository.Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
            Assert.NotNull(result);
            Assert.IsType<DepartmentDto>(result);
            Assert.Equal(mockDepartmentDto.Id, result.Id);
        }
    }
}
