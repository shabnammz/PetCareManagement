using Microsoft.EntityFrameworkCore;
using PetCareManagement.Domain.Entities;

namespace PetCareManagement.Persistence.Contexts.Common
{
    internal static class GlobalQueryFilter
    {
        private static void ApplyQueryFilter<T>(this ModelBuilder builder) where T : SoftDeletableBaseEntity, new()
        {
            builder.Entity<T>().HasQueryFilter(x => x.IsDeleted == false);
        }

        public static void ApplyAllQueriesFilters(this ModelBuilder builder)
        {
            builder.ApplyQueryFilter<Appointment>();
            builder.ApplyQueryFilter<Customer>();
            builder.ApplyQueryFilter<ServiceProvider>();
            builder.ApplyQueryFilter<Product>();
            builder.ApplyQueryFilter<Category>();
            builder.ApplyQueryFilter<PetSpecies>();
            builder.ApplyQueryFilter<PetBreed>();
        }
        
    }
}
