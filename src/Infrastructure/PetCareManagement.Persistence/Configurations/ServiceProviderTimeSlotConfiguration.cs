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
    internal class ServiceProviderTimeSlotConfiguration : IEntityTypeConfiguration<ServiceProviderTimeSlot>
    {
        public void Configure(EntityTypeBuilder<ServiceProviderTimeSlot> builder)
        {
            builder.HasKey(spt => new { spt.ServiceProviderId, spt.TimeSlotId });

            builder.Property(spt => spt.IsAvailable)
                .IsRequired()
                .HasDefaultValue(true);

            builder.HasOne(spt => spt.ServiceProvider)
            .WithMany(sp => sp.ServiceProviderTimeSlots)
            .HasForeignKey(spt => spt.ServiceProviderId)
            .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(spt => spt.TimeSlot)
                .WithMany(ts => ts.ServiceProviderTimeSlots)
                .HasForeignKey(spt => spt.TimeSlotId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
