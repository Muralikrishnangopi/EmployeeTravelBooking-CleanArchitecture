
using Employee_TravelBooking.Application.Exceptions;
using System.Net;

namespace EmployeeTravelBooking.Api.Middleware
{
    public class GlobalExceptionMiddleware:IMiddleware
    {
        //private readonly RequestDelegate _next;
        //public GlobalExceptionMiddleware(RequestDelegate requestDelegate) 
        //{
        //    //_next = requestDelegate;
        //}

        public async Task InvokeAsync(HttpContext context, RequestDelegate _next)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

      

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            HttpStatusCode statusCode=HttpStatusCode.InternalServerError;
            switch(ex)
            {
                case NotFoundException NotFound:
                    statusCode=HttpStatusCode.NotFound;
                    break;
                default:
                    statusCode=HttpStatusCode.BadRequest;
                    break;
            }

            context.Response.StatusCode = (int)statusCode;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(ex.ToString());
        }
    }
}
