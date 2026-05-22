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
    public class MedicalRecordConfiguration : IEntityTypeConfiguration<MedicalRecord>
    {
        public void Configure(EntityTypeBuilder<MedicalRecord> builder)
        {
            builder.HasKey(mr => mr.Id);

            builder.Property(mr => mr.RecordDate)
                .IsRequired();

            builder.Property(mr => mr.Diagnosis)
                .IsRequired()
                .HasMaxLength(512);

            builder.Property(mr => mr.Treatment)
                .HasMaxLength(512);

            builder.Property(mr => mr.Notes)
                .HasMaxLength(1024);

            builder.HasOne(mr => mr.ServiceProvider)
            .WithMany(sp => sp.MedicalRecords)
            .HasForeignKey(mr => mr.ServiceProviderId)
            .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(mr => mr.Pet)
                .WithMany(p => p.MedicalRecords)
                .HasForeignKey(mr => mr.PetId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
