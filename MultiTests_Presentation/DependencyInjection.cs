
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using MultiTests_Application.Interfaces;
using MultiTests_Application.Interfaces.Repositories;
using MultiTests_Application.Interfaces.Services;
using MultiTests_Application.Services;
using MultiTests_Domain.Entities;
using MultiTests_Domain.Options;
using MultiTests_Infrastructure.Context;
using MultiTests_Infrastructure.Repositories;
using MultiTests_Presentation.Common;

namespace MultiTests_Presentation;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentation(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();
        services.AddTransient<GlobalExceptionHandlerMiddleware>();
        services.AddAuth(configuration);
        services.AddDependencies();
        services.AddIdentity<UserEntity, IdentityRole<Guid>>(options =>
        {
                options.Password.RequireDigit = false;
                options.Password.RequiredLength = 6;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
        })
            .AddEntityFrameworkStores<MultiTestsDbContext>();

        services.AddOptions(configuration);
        return services;
    }
    public static IServiceCollection AddDependencies(this IServiceCollection services)
    {
        services.AddScoped<IAuthRepository, AuthRepository>();
        services.AddScoped<IDispatcher, Dispatcher>();

        services.AddSingleton<IJwtService, JwtService>();
        return services;
    }
    public static IServiceCollection AddOptions(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<MultiTests_Domain.Options.TokenOptions>(opt =>
        {
            opt.Issuer = configuration["TokenOptions:Issuer"]!;
            opt.Audience = configuration["TokenOptions:Audience"]!;
            opt.SecretKey = configuration["TokenOptions:SecretKey"]!;
            opt.LifeTime = int.Parse(configuration["TokenOptions:LifeTime"] ?? "0");
        });
        return services;
    }
    public static IServiceCollection AddAuth(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["TokenOptions:Issuer"],
                    ValidAudience = configuration["TokenOptions:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        System.Text.Encoding.UTF8.GetBytes(configuration["TokenOptions:SecretKey"]!)),
                    ClockSkew = TimeSpan.Zero
                };
            });

        services.AddAuthorization(options =>
        {
           options.DefaultPolicy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .Build();
        });

        return services;
    }
}
