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
    public class RegistrationCodeConfiguration : IEntityTypeConfiguration<RegistrationCode>
    {
        public void Configure(EntityTypeBuilder<RegistrationCode> builder)
        {
            builder.HasKey(rc => rc.Id);

            builder.Property(rc => rc.Code)
                .IsRequired()
                .HasMaxLength(50);
                
            builder.HasIndex(rc => rc.Code)
                .IsUnique();

            builder.Property(rc => rc.UsedByServiceProviderId)
                .IsRequired(false);

            builder.HasOne(rc => rc.ServiceProvider)
                .WithOne(sp => sp.RegistrationCode)
                .HasForeignKey<RegistrationCode>(rc => rc.UsedByServiceProviderId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
