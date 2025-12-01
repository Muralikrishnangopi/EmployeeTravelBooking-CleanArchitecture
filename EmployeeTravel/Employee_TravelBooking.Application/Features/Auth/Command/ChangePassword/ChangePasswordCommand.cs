using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.Auth.Command.ChangePassword
{
    public class ChangePasswordCommand:IRequest<bool>
    {
        public string? EmailId { get; set; }

        public string? OldPassword { get; set; }

        public string? NewPassword { get; set; }
    }
}
