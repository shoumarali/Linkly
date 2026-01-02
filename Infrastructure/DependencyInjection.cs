using Application.Common.Interfaces;
using Application.Common.Jwt;
using Domain.Repositories;
using Infrastructure.Data;
using Infrastructure.Dtos;
using Infrastructure.Identity;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection service, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new NullReferenceException("The connection string is null");

        service.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseSqlServer(connectionString);
        });

        service.AddScoped<IApplicationDbContext, ApplicationDbContext>();
        
        service.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredUniqueChars = 0;
                options.Password.RequiredLength = 6;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddSignInManager<SignInManager<ApplicationUser>>()
            .AddDefaultTokenProviders();
        
        
        
        service.AddScoped<IIdentityService, IdentityService>();
        service.AddScoped<ITokenService, TokenService>();
        service.AddScoped<IRefreshTokenRepo,RefreshTokenRepo>();
        service.AddScoped<ITwoFactorAuthService, TwoFactorAuthService>();
        service.AddScoped<IUserOtpRepo,UserOtpRepo>();
        service.AddScoped<IOtpRequestTokenRepo, OtpRequestTokenRepo>();
        service.AddScoped<ILinkRepo, LinkRepo>();
        
        var emailSettings = configuration.GetSection("Email").Get<EmailSettings>();
        service.AddSingleton(emailSettings);
        
        service.AddSingleton<IBackgroundEmailQueue, BackgroundEmailQueue>();
        service.AddHostedService<EmailWorker>();
        service.AddScoped<IBackgroundEmailSender, BackgroundEmailSender>();
        service.AddScoped<IEmailService, EmailService>();
        
        service.AddHostedService<TokenCleanupService>();
        
        return service;
    }
}