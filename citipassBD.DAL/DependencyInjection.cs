using citipassBD.DAL.EF;
using citipassBD.DAL.Repositories;
using citipassBD.DAL.Repositories.Implementations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace citipassBD.DAL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDataAccess(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<AppDbContext>(o => o.UseSqlServer(connectionString));
            services.AddScoped<IUserRepository, UserRepository>();
            return services;
        }
    }
}
