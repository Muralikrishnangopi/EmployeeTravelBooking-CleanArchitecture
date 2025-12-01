using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Domain;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBookin.Tests.Mock
{
    public static class MockEmployeeRepository
    {
        public static Mock<IEmployeeRepository> getAdminRepository()
        {
            var admins = new List<Employee>
            {
                new Employee() {Id=1,Email="mk@m.com",PhoneNumber="6381404211",Role="Admin",DepartmentId=1 },
                new Employee() {Id=2,Email="Anil@m.com",PhoneNumber="6381404212",Role="Admin",DepartmentId=1 }
            };

            var mockRepo = new Mock<IEmployeeRepository>();
            mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(admins);
            mockRepo.Setup(r => r.CreateAsync(It.IsAny<Employee>())).Returns((Employee employee) =>
            {
                admins.Add(employee);
                return Task.CompletedTask;
            });

            return mockRepo;
        }
    }
}
