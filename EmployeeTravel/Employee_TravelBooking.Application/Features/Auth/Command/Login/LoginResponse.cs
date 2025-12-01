using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.Auth.Command.Login
{
    public class LoginResponse
    {
        public string? Role { get; set; }
        public object? User { get; set; }

    }
}
