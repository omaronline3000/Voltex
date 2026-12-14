using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;
using Voltex.Core.Interfaces;
using Voltex.Core.Services;
using Voltex.Core.Sharing;
using Voltex.Infrastructure.Data;
using Voltex.Infrastructure.Repositories;
using Voltex.Infrastructure.Services;

namespace Voltex.Infrastructure
{
    public static class InfrastructureRegisteration
    {
        public static IServiceCollection InfrastuctureConfiguration(this IServiceCollection services, IConfiguration configure)
        {
            services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IGenerateTokenService, GenerateTokenService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IdentitySeeder>();

            services.Configure<EmailSettings>(configure.GetSection("EmailSettings"));
            services.Configure<PaymobSettings>(configure.GetSection("Paymob"));
            services.AddHttpClient("Paymob", (serviceProvider, client) =>
            {
                var settings = serviceProvider.GetRequiredService<IOptions<PaymobSettings>>().Value;
                
                client.BaseAddress = new Uri(settings.BaseUrl);

                client.Timeout = TimeSpan.FromSeconds(30);

                client.DefaultRequestHeaders.Accept.Add(
                        new MediaTypeWithQualityHeaderValue("application/json"));
            });
            services.AddScoped<PaymobClient>();
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<PaymobWebhookService>();
            // Regisetr File Uploading Service
            var webRoot = Path.Combine(Directory.GetCurrentDirectory(),"wwwroot");
            Directory.CreateDirectory(webRoot);
            services.AddSingleton<IFileProvider>(
                new PhysicalFileProvider(webRoot));



            // Register Storage and Caching
            services.AddSingleton<IConnectionMultiplexer>(i =>
            {
                return ConnectionMultiplexer.Connect(configure.GetConnectionString("redis")!);
            });

            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseLazyLoadingProxies().UseNpgsql(configure.GetConnectionString("Postgres"));
            });

            return services;
        } 
    }
}
