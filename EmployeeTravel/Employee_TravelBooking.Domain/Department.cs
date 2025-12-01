using Employee_TravelBooking.Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Employee_TravelBooking.Domain
{
    public class Department:BaseEntity
    {   
        public string Name { get; set; }
        [JsonIgnore]
        public virtual ICollection<Employee>? Employees { get; set; }
    }
}
