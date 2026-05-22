using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCareManagement.Domain.Entities;

namespace PetCareManagement.Persistence.Configurations
{
    internal class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(c => c.Name)
                .IsRequired()
                .HasColumnType("NVARCHAR(150)");

            builder.HasIndex(c => c.Name)
                .IsUnique();

            builder.Property(ps => ps.CreatedAt)
               .IsRequired();

            builder.Property(ps => ps.CreatedBy)
                .HasMaxLength(50)
                .HasDefaultValue("Admin");

            builder.Property(ps => ps.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);


        }
    }
}
