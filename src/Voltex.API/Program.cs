using Asp.Versioning;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Voltex.API.Middlewares;
using Voltex.Core.Entities.Auth;
using Voltex.Core.Helpers;
using Voltex.Core.Services;
using Voltex.Infrastructure;
using Voltex.Infrastructure.Data;
using Voltex.Infrastructure.Services;
namespace Voltex.API
{
    public class Program
    {
        public async static Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);



            // ========================================================> Add services to the container.


            // Custom Services Registeration
            builder.Services.InfrastuctureConfiguration(builder.Configuration);
            builder.Services.AddSingleton<IImageManagementService, ImageManagementService>();
            
            // Packages Services Registeration
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddAutoMapper(
                cfg => { },
                AppDomain.CurrentDomain.GetAssemblies());

            builder.Services.AddIdentity<AppUser, IdentityRole>( options=>
            {
                options.User.RequireUniqueEmail = true;
            })
                .AddEntityFrameworkStores<AppDbContext>()
                .AddDefaultTokenProviders();

            builder.Host.UseSerilog((context, configuration) =>
                configuration.ReadFrom.Configuration(context.Configuration));
            // Built-in Services Registeration
            builder.Services.AddControllers();
            builder.Services.AddProblemDetails();
            builder.Services.AddCors( options =>
            {
                options.AddPolicy("Default Policy", config =>
                {
                    config.AllowAnyOrigin()
                    .AllowAnyHeader()
                    .AllowAnyMethod();
                });
                
            });
            builder.Services.AddRateLimiter(options =>
            {
                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                 RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? ".",
                        factory: partition => new FixedWindowRateLimiterOptions()
                        {
                            PermitLimit = 8,
                            Window = TimeSpan.FromSeconds(30),
                            QueueLimit = 0
                        })
                    );

                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
               // options.AddSlidingWindowLimiter();
                //options.AddTokenBucketLimiter();
                //options.AddConcurrencyLimiter();
            });

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            }).AddCookie(optios =>
            {
                optios.Cookie.Name = "token";
                optios.Events.OnRedirectToLogin = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return Task.CompletedTask;
                };
            }).AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.RequireHttpsMetadata = false;
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:SecretKey"])),
                    ValidateIssuer = true,
                    ValidIssuer = builder.Configuration["JWT:Issuer"],
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero
                };
                options.Events = new JwtBearerEvents()
                {
                    OnMessageReceived = context =>
                    {
                        context.Token = context.Request.Cookies["token"];
                        return Task.CompletedTask;
                    }
                };
            });
            builder.Services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
                options.ApiVersionReader = new UrlSegmentApiVersionReader();
            }).AddMvc();

            builder.Services.Configure<AdminData>(builder.Configuration.GetSection("AdminData"));
            
            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var seeder = scope.ServiceProvider
                    .GetRequiredService<IdentitySeeder>();

                await seeder.SeedAdminAsync();
            }

            // ============================================> Configure the HTTP request pipeline. 

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            else
            {
                app.UseHsts();
            }


            app.UseMiddleware<AddCorelationIdMiddleware>();
            app.UseSerilogRequestLogging();
            app.UseMiddleware<SecurityMiddleware>();
            app.UseExceptionHandler(config =>
            {
                config.Run(async contex =>
                {
                    contex.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    contex.Response.ContentType = "application/json";

                    await contex.Response.WriteAsJsonAsync(new
                    {
                        status = StatusCodes.Status500InternalServerError,
                        message = $"Internal Error, Plese Contact the Developer {builder.Configuration["Developer Mail"]}.",
                        traceid = contex.TraceIdentifier
                    });
                });
            });
            app.UseCors("Default Policy");
            app.UseStatusCodePages();
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseRateLimiter();
            app.UseStaticFiles();
            app.MapControllers();

            app.Run();

        }
    }
}
