using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PetCareManagement.Application.Interfaces.Repositories;
using PetCareManagement.Application.Interfaces.Repositories.Generic;
using PetCareManagement.Application.Interfaces.Services;
using PetCareManagement.Domain.Entities;
using PetCareManagement.Persistence.Contexts;
using PetCareManagement.Persistence.Implementations.Repositories;
using PetCareManagement.Persistence.Implementations.Repositories.Generic;
using PetCareManagement.Persistence.Implementations.Services;

namespace PetCareManagement.Persistence
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddPersistenceServices(this IServiceCollection services,IConfiguration config)
        {
            services.AddDbContext<AppDbContext>(opt =>
               opt.UseSqlServer(config.GetConnectionString("Default"))
           );

            services.AddIdentity<AppUser, IdentityRole>(opt =>
            {
                opt.Password.RequireDigit = true;
                opt.Password.RequireLowercase = true;
                opt.Password.RequireUppercase = true;
                opt.Password.RequireNonAlphanumeric = false;
                opt.Password.RequiredLength = 8;
                opt.Password.RequiredUniqueChars = 1;

                opt.User.RequireUniqueEmail = true;

                opt.Lockout.AllowedForNewUsers = true;
                opt.Lockout.MaxFailedAccessAttempts = 5;
                opt.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(3);


                opt.SignIn.RequireConfirmedEmail = true;

            }).AddDefaultTokenProviders().AddEntityFrameworkStores<AppDbContext>();


            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IAppointmentRepository, AppointmentRepository>();
            services.AddScoped<ITimeSlotRepository, TimeSlotRepository>();
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IPetBreedRepository, PetBreedRepository>();
            services.AddScoped<IPetRepository, PetRepository>();
            services.AddScoped<IPetSpeciesRepository, PetSpeciesRepository>();
            services.AddScoped<IRegistrationCodeRepository, RegistrationCodeRepository>();
            services.AddScoped<IAdoptionRequestRepository, AdoptionRequestRepository>();
            services.AddScoped<IAppointmentRepository, AppointmentRepository>();

            services.AddScoped<ITimeSlotService, TimeSlotService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IPetBreedService, PetBreedService>();
            services.AddScoped<IPetSpeciesService, PetSpeciesService>();
            services.AddScoped<IPetService, PetService>();
            services.AddScoped<IFileStorageService, CloudinaryService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IRegistrationCodeService, RegistrationCodeService>();
            services.AddScoped<IAdoptionRequestService, AdoptionRequestService>();
            services.AddScoped<IAppointmentService, AppointmentService>();
            services.AddScoped<IEmailService, EmailService>();



            return services;
        }
    }
}
