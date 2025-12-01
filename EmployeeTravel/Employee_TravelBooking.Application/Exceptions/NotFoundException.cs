using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Exceptions
{
    public class NotFoundException:Exception
    {
        public NotFoundException(string message):base(message) 
        { }
        public NotFoundException(string message, object key) : base($"{message} ({key}) was not found")
        {
            
        }
    }
}
