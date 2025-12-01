using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.Auth.Queries.VerifyEmail
{
    public class VerifyEmailQuery:IRequest<bool>
    {
        public string Email { get; set; }
    }
}
