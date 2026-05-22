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
    public class VaccinationRecordConfiguration : IEntityTypeConfiguration<VaccinationRecord>
    {
        public void Configure(EntityTypeBuilder<VaccinationRecord> builder)
        {
            builder.HasKey(vr => vr.Id);

            builder.Property(vr => vr.VaccineName)
                .IsRequired()
                .HasMaxLength(128);

            builder.Property(vr => vr.VaccinationDate)
                .IsRequired();

            builder.Property(vr => vr.Notes)
                .HasMaxLength(512);

            builder.HasOne(vr => vr.ServiceProvider)
                .WithMany(sp=>sp.VaccinationRecords)
                .HasForeignKey(vr => vr.ServiceProviderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(vr => vr.Pet)
                .WithMany(p => p.Vaccinations)
                .HasForeignKey(vr => vr.PetId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
