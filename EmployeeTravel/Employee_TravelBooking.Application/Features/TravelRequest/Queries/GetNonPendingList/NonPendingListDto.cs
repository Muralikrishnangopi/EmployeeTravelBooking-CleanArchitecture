using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetNonPendingList
{
    public class NonPendingListDto
    {
        public string FullName { get; set; }
        public int Id { get; set; }
        public DateOnly? StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string Purpose { get; set; }
        public string Status { get; set; }
        public string Client { get; set; }
        public string Comments { get; set; }
        public DateOnly? ApprovedDate { get; set; }
        public string TravelIn { get; set; }
        public string TripType {  get; set; }
        public string BusinessImpact {  get; set; }
        public int EmployeeId {  get; set; }
    }
}
