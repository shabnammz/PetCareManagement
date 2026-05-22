using PetCareManagement.MVC.Middlewares;
using PetCareManagement.MVC.Services.Implementations;
using PetCareManagement.MVC.Services.Interfaces;
using System.Net.Http.Headers;

namespace PetCareManagement.MVC
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddMvcServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpContextAccessor();

            services.AddHttpClient("Api", client =>
            {
                client.BaseAddress = new Uri(configuration["ApiSettings:BaseUrl"]!);
                client.DefaultRequestHeaders.Accept.Add(
                    new MediaTypeWithQualityHeaderValue("application/json"));
            });

            services.AddTransient<AuthTokenHandler>();
            services.AddHttpClient<IAuthClientService, AuthClientService>(client =>
            {
                client.BaseAddress = new Uri(configuration["ApiSettings:BaseUrl"]!);
            })
            .AddHttpMessageHandler<AuthTokenHandler>();


            services.AddScoped<ICategoryClientService, CategoryClientService>();
            services.AddScoped<ISpeciesClientService, SpeciesClientService>();
            services.AddScoped<IProductClientService, ProductClientService>();
            services.AddScoped<IBreedClientService, BreedClientService>();
            services.AddScoped<IRegistrationCodeClientService, RegistrationCodeClientService>();
            services.AddScoped<ITimeSlotClientService, TimeSlotClientService>();
            services.AddScoped<IPetClientService, PetClientService>();


            services.AddExceptionHandler<MvcExceptionHandler>();
            services.AddProblemDetails();

            return services;
        }
    }
}
