using Backend.Application.Contracts;
using Backend.Application.Domain.Models.Identity;
using Backend.Application.Models.Identity;
using Backend.Infraestructure.Persistence;
using Backend.Infraestructure.Repositories;
using Backend.Infraestructure.Schemes;
using Backend.Infraestructure.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Backend.Infraestructure
{
    public static class InfraestructureServiceRegistration
    {
        public static IServiceCollection AddInfraestructureService(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<UniversityDbContext>(options => options.UseMySql(config.GetConnectionString("ConnectionString"), ServerVersion.AutoDetect(config.GetConnectionString("ConnectionString"))));

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddTransient<IAuthService, AuthService>();

            //config password

            services.Configure<IdentityOptions>(options =>
            {
                options.Password.RequireDigit = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 1;
            });

            //JWT
            services.Configure<JWTSettings>(config.GetSection("JwtSettings"));

            services.AddIdentity<ApplicationUser, IdentityRole>().AddEntityFrameworkStores<UniversityDbContext>().AddDefaultTokenProviders();
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(config["JwtSettings:Key"])),
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = true,
                RequireExpirationTime = false,
                ClockSkew = TimeSpan.Zero
            };

            services.AddSingleton(tokenValidationParameters);

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.TokenValidationParameters = tokenValidationParameters;
            }).AddScheme<AuthenticationSchemeOptions, CustomAuthenticationScheme>(CustomAuthenticationScheme.CustomScheme, _ =>
            {
            });


            return services;
        }
    }
}
