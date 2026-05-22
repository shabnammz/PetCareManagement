using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PetCareManagement.Application.Interfaces.Services;
using PetCareManagement.Infrastructure.Abstractions;
using PetCareManagement.Infrastructure.Implementations;
using PetCareManagement.Infrastructure.Stripe;
using PetCareManagement.Persistence.Implementations.Services;
using Stripe;

namespace PetCareManagement.Infrastructure
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices( this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<StripeSettings>(
                configuration.GetSection("Stripe"));

            StripeConfiguration.ApiKey = configuration["Stripe:SecretKey"];


            services.AddScoped<IStripeSubscriptionService, StripeSubscriptionService>();
            services.AddScoped<IStripeWebhookService, StripeWebhookService>();



            return services;
        }
    }
}
