using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.Admin.Queries.GetAllManagers
{
    public class GetAllManagersQueryValidator:AbstractValidator<GetAllManagersQuery>
    {
        public GetAllManagersQueryValidator()
        {
            RuleFor(x => x).Must(x => false).WithMessage("This query is currently not allowed.");

        }
    }
}
