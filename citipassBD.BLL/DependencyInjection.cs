using citipassBD.BLL.Services.Implementations;
using citipassBD.BLL.Services.Interfaces;
using citipassBD.DAL;
using citipassBD.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace citipassBD.BLL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessLogic(this IServiceCollection services,string connectionString)
        {
            // Register Data Access Layer
            services.AddDataAccess(connectionString);

            // Register User Management Service
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ICitizenService, CitizenService>();

            // Register Password Hasher
            services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
            // Authentication services
            services.AddScoped<IAuthenticationService, AuthenticationService>();
            services.AddScoped<ITokenService, TokenService>();

            return services;

        }
    }
}