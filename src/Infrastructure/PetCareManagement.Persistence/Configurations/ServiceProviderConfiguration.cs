using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCareManagement.Domain.Entities;

namespace PetCareManagement.Persistence.Configurations
{
    internal class ServiceProviderConfiguration : IEntityTypeConfiguration<ServiceProvider>
    {
        public void Configure(EntityTypeBuilder<ServiceProvider> builder)
        {
            builder.HasKey(sp => sp.Id);

            builder.Property(sp => sp.CreatedBy)
                .IsRequired()
                .HasMaxLength(128)
                .HasDefaultValue("Admin");

            builder.Property(sp => sp.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(sp => sp.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(sp => sp.UpdatedAt)
                .IsRequired(false);

            builder.Property(sp => sp.AppUserId)
                .IsRequired()
                .HasMaxLength(450);


            builder.Property(x => x.RegistrationCodeUsed)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(sp => sp.ExperienceYears)
                .IsRequired();

            builder.Property(sp => sp.ProviderType)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(sp=>sp.Info)
                .IsRequired(false)
                .HasMaxLength(1024);

            builder.HasQueryFilter(sp => !sp.IsDeleted);

        }
    }
}
