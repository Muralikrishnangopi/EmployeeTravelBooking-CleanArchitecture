using Employee_TravelBooking.Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Employee_TravelBooking.Domain
{
    public class Employee:BaseEntity
    {
      
        public string? FullName { get; set; }

        public DateOnly? DOB { get; set; }



        public string? Email { get; set; }
        public string? Password { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Role { get; set; }

        [ForeignKey("Department")]
        public int DepartmentId { get; set; }
        [JsonIgnore]
        public Department? Department { get; set; }


        public int? ManagerId { get; set; }  // Make ManagerId nullable

        [JsonIgnore]
        public Employee? Manager { get; set; }  // Self-referencing relationship

        [JsonIgnore]
        public virtual ICollection<TravelRequest>? TravelRequests { get; set; }

        [JsonIgnore]
        public virtual ICollection<Employee>? Subordinates { get; set; }  // Collection of employees under this manager
    }
}
