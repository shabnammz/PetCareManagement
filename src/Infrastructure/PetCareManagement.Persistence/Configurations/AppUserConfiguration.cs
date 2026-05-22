using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetCareManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Persistence.Configurations
{
    internal class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
    {
        public void Configure(EntityTypeBuilder<AppUser> builder)
        {
            builder.Property(u=>u.Name)
                .IsRequired()
               .HasMaxLength(50);

            builder.Property(u => u.Surname)
               .IsRequired()
               .HasMaxLength(50);

            builder.Property(u => u.Image)
               .IsRequired()
               .HasMaxLength(512);

            builder.Property(u => u.Gender)
                .IsRequired();

            builder.Property(u => u.Age)
                .IsRequired();

            builder.ToTable(u => u.HasCheckConstraint("CK_AppUser_Age", 
                "[Age] >= 18 AND [Age] <= 100"));

            builder.HasOne(u => u.Customer)
            .WithOne(c => c.AppUser)
            .HasForeignKey<Customer>(c => c.AppUserId)
            .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(u => u.ServiceProvider)
                .WithOne(s => s.AppUser)
                .HasForeignKey<ServiceProvider>(s => s.AppUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
