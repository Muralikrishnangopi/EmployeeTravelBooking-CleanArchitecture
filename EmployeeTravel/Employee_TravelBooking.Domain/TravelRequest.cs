using Employee_TravelBooking.Domain.Common;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Employee_TravelBooking.Domain
{
    public class TravelRequest:BaseEntity
    {
        public DateOnly? StartDate { get; set; }

        public DateOnly? EndDate { get; set; }
        public string? Origin { get; set; }

        public string? Destination { get; set; }


        public string? Purpose { get; set; }

        public string? Status { get; set; }

        public string? Client { get; set; }

        public string? BusinessImpact { get; set; }

        public string? TripType { get; set; }

        public string? Comments { get; set; } = "NA";

        public DateOnly? ApprovedDate { get; set; } = null;

        public string? TravelIn { get; set; }

        public int? ManagerId { get; set; }

        public int EmployeeId { get; set; }

        [JsonIgnore]
        public Employee? Employee { get; set; }
    }
}
