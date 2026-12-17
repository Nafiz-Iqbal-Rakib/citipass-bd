using citipassBD.BLL.Services.Implementations;
using citipassBD.BLL.Services.Interfaces;
using citipassBD.DAL;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace citipassBD.BLL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessLogic(this IServiceCollection services, string connectionString)
        {
            services.AddDataAccess(connectionString);   // BLL wires up the DAL
            services.AddScoped<IUserService, UserService>();
            return services;
        }
    }
}
