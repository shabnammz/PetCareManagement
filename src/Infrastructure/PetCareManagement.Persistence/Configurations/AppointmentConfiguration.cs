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
    internal class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            builder.HasKey(a=>a.Id);

            builder.Property(a => a.AppUserId)
                .IsRequired()
                .HasMaxLength(450);

            builder.Property(a => a.AppointmentDate)
                .IsRequired()
                .HasColumnType("DATE");

            builder.Property(a => a.Notes)
                .IsRequired(false)
                .HasMaxLength(512);

            builder.Property(a => a.CancellationReason)
                .HasMaxLength(512);

            builder.Property(a => a.AppointmentStatus)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(a => a.AppointmentType)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(a => a.CustomerId)
                .IsRequired();

            builder.Property(a => a.ServiceProviderId)
                .IsRequired();

            builder.Property(a => a.TimeSlotId)
                .IsRequired();

            builder.HasIndex(a => new { a.AppointmentDate, a.TimeSlotId, a.ServiceProviderId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

            builder.HasOne(a => a.AppUser)
                .WithMany(u => u.Appointments)
                .HasForeignKey(a => a.AppUserId)
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Customer)
                .WithMany(c => c.Appointments)
                .HasForeignKey(a => a.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.ServiceProvider)
                .WithMany(sp => sp.Appointments)
                .HasForeignKey(a => a.ServiceProviderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.TimeSlot)
                .WithMany(ts => ts.Appointments)
                .HasForeignKey(a => a.TimeSlotId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
