using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Application.Features.Identity.Jobs;
using Ecommerce.Domain.Features.Result;
using Ecommerce.Infrastructure.BackgroundJobs;
using Ecommerce.Infrastructure.Data;
using Ecommerce.Infrastructure.Data.Interceptors;
using Ecommerce.Infrastructure.Errors;
using Ecommerce.Infrastructure.Helper;
using Ecommerce.Infrastructure.Identity.Models;
using Ecommerce.Infrastructure.Identity.Services;
using Ecommerce.Infrastructure.Options;
using Ecommerce.Infrastructure.Services;
using Hangfire;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Org.BouncyCastle.Crypto.Signers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Infrastructure
{
    public static class DependencyInjection
    {
        
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var fronteneUrl = configuration["Frontend:Url"]
    ?? throw new InvalidOperationException("Frontend:Url missing");


            var connectionString = configuration.GetConnectionString("DefaultConnection");

            ArgumentNullException.ThrowIfNull(connectionString);

            services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();

            services.AddDbContext<AppDbContext>((sp, options) =>
            {
                options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());
                options.UseSqlServer(connectionString);
            });

            services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<AppDbContext>());

            services.AddOptions<JwtOptions>()
                .BindConfiguration("JwtSettings")
                .ValidateDataAnnotations()
                .ValidateOnStart();

            var jwtSetting = configuration.GetSection("JwtSettings").Get<JwtOptions>();

            services.AddIdentity<AppUser, IdentityRole>(options =>
            {
                // Configure Password Settings
                options.Password.RequiredLength = 9;
                options.Password.RequireDigit = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequiredUniqueChars = 1;
                options.SignIn.RequireConfirmedAccount = false;
                options.User.RequireUniqueEmail = true;

                // Default Lockout settings.
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;

            })
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders()
.AddSignInManager();


            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {


                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateAudience = true,
                    ValidateIssuer = true,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSetting?.Issuer,
                    ValidAudience = jwtSetting?.Audience,

                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtSetting!.Secret))
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        context.Token =
                            context.Request.Cookies["access_token"];


                        return Task.CompletedTask;
                    }
                };

            })
            .AddGoogleOpenIdConnect(options =>
            {
                options.ClientId = configuration["Authentication:Google:ClientId"];
                options.ClientSecret = configuration["Authentication:Google:ClientSecret"];
                options.SignInScheme = IdentityConstants.ExternalScheme; // save temporary data in external cookie
                options.SaveTokens = false;
                options.UsePkce = true;// this is Default 

                options.Scope.Add("profile");// i ask from google to send their info like name , picture , etc...
                options.Scope.Add("email");// i ask from google to send their email with id token 



                options.CallbackPath = "/signin-google";

                var error = InfrastructureErrors.GoogleAuhtenticatedFailed;

                var errorCode = Uri.EscapeDataString(error.Code);   // to handle url format
                var errorMessage = Uri.EscapeDataString(error.Description);// to handle url format


                // when user cancel or anything go worng
                options.Events.OnRemoteFailure = ctx =>
                {

                    ctx.Response.Redirect($"{fronteneUrl}/login?error={errorCode}&message={errorMessage}");
                    ctx.HandleResponse();

                    return Task.CompletedTask;

                };


            });

         



            services.AddHangfire(config => config
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseSqlServerStorage(configuration.GetConnectionString("HangfireConnection")));

           
            // Add the processing server as IHostedService
            services.AddHangfireServer(options =>
            {
                options.Queues = HangfireQueues.All;
            });


            services.Configure<EmailOptions>(configuration.GetSection("MailSettings"));
            services.Configure<JwtOptions>(configuration.GetSection("JwtSettings"));


            services.AddScoped<EmailSenderService>();
            services.AddScoped<EmailConfirmationJob>();
            services.AddScoped<IEmailConfirmationEmailScheduler, HangfireConfirmationEmailScheduler>();
            services.AddScoped<ISendResetPasswordCodeScheduler, HangfireSendResetPasswordCodeSheduler>();
            services.AddScoped<ITokenProvider, TokenProvider>();
            services.AddScoped<IIdentityService, IdentityService>();
            services.AddScoped<IEmailNotification, EmailSenderService>();
            services.AddScoped<IEmailBodyBuilder, EmailBodyBuilder>();
            services.AddScoped<IPermissionService, PermissionService>();
            services.AddScoped<IExternalAuthService, ExternalAuthSerivce>();
            services.AddHttpContextAccessor();





            return services;

        }
    }
}
