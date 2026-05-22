using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCareManagement.Domain.Entities;

namespace PetCareManagement.Persistence.Configurations
{
    internal class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.HasKey(c=>c.Id);

            builder.Property(c => c.CreatedBy)
                .IsRequired()
                .HasMaxLength(128)
                .HasDefaultValue("Admin");

            builder.Property(c => c.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(c => c.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(c => c.UpdatedAt)
                .IsRequired(false);

            builder.Property(c => c.AppUserId)
                .IsRequired(false)
                .HasMaxLength(450);

            builder.HasIndex(c => c.AppUserId)
                .IsUnique();
            builder.HasQueryFilter(c => !c.IsDeleted);
        }
    }
}
