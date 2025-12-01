using Employee_TravelBooking.Application.Features.TravelRequest.Queries.GetAllTravelRequestForManager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBookin.Tests.MockData
{
    public class TravelRequestControllerMockData
    {
        public static List<TravelRequestForManagerDto> MockData()
        {
            return new List<TravelRequestForManagerDto>
            {
                new TravelRequestForManagerDto() {Id=1,FullName="Murali",Origin="CHN",StartDate=new DateOnly(2000, 1, 3),EndDate=new DateOnly(2001, 1, 3),TravelIn="Domestic",Destination="HYD"},
                new TravelRequestForManagerDto() {Id=2,FullName="MuraliKrish",Origin="CHN",StartDate=new DateOnly(2001, 11, 3),EndDate=new DateOnly(2002, 1, 3),TravelIn="Domestic",Destination="HYD"}
            };
        }
    }
}
