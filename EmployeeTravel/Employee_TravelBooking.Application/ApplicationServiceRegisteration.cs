using Employee_TravelBooking.Application.Features.Admin.Queries.GetAllManagers;
using Employee_TravelBooking.Application.Features.Auth.Queries.VerifyEmail;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application
{
    public static class ApplicationServiceRegisteration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(Assembly.GetExecutingAssembly());
            services.AddMediatR(Assembly.GetExecutingAssembly());
            services.AddValidatorsFromAssemblyContaining<GetAllManagersQueryValidator>();
            services.AddValidatorsFromAssemblyContaining<VerifyEmailQueryValidator>();
            return services;
        }
    }
}
