using Employee_TravelBooking.Application.Features.Department.Queries.GetAllDepartment;
using Employee_TravelBooking.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.Employee.Queries.GetAllEmployee
{
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public DateOnly? DOB { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Role { get; set; }  // Admin, Manager, Employee

        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public int? ManagerId { get; set; }  // Optional for Employees
        public string? ManagerName { get; set; }
        public string? Token { get; set; }

    }
}
