using Employee_TravelBooking.Application.Features.Employee.Queries.GetAllEmployee;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetAllTravelRequest
{
    public class TravelRequestDto
    {
        public int Id { get; set; }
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

        public Domain.Employee? Employee { get; set; }
    }
}
