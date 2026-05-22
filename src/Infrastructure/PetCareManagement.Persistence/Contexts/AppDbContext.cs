using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PetCareManagement.Domain.Entities;
using PetCareManagement.Persistence.Contexts.Common;
using System.Reflection;

namespace PetCareManagement.Persistence.Contexts
{
    public class AppDbContext:IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            builder.ApplyAllQueriesFilters();

            base.OnModelCreating(builder);
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<ServiceProvider> ServiceProvider { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<TimeSlot> TimeSlot { get; set; }
        public DbSet<AdoptionRequest> AdoptionRequests { get; set; }
        public DbSet<Pet> Pets { get; set; }    
        public DbSet<PetBreed> PetBreeds { get; set; }
        public DbSet<PetSpecies> PetSpecies { get; set; }
        public DbSet<MedicalRecord> MedicalRecords { get; set; }
        public DbSet<VaccinationRecord> VaccinationRecords { get; set; }
        public DbSet<ServiceProviderTimeSlot> ServiceProviderTimeSlots { get; set; }
        public DbSet<ServiceProviderRating> ServiceProviderRatings { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<RegistrationCode> RegistrationCodes { get; set; }  
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<PlanService> PlanServices { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
    }
}   
