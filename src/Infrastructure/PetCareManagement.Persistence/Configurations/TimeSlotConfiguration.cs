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
    internal class TimeSlotConfiguration : IEntityTypeConfiguration<TimeSlot>
    {
        public void Configure(EntityTypeBuilder<TimeSlot> builder)
        {
            builder.HasKey(ts => ts.Id);

            builder.Property(ts => ts.StartTime)
                .IsRequired()
                .HasColumnType("TIME");

            builder.Property(ts => ts.EndTime)
                .IsRequired()
                .HasColumnType("TIME");

            builder.Property(ts => ts.CreatedAt)
            .IsRequired();

            builder.Property(ts => ts.CreatedBy)
                .HasMaxLength(50)
                .HasDefaultValue("Admin");

            builder.Property(ts => ts.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            builder.HasIndex(ts => new { ts.StartTime, ts.EndTime }).IsUnique();

            builder.HasData(
                new TimeSlot { Id = 1, StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(10, 0), CreatedAt = DateTime.Now, CreatedBy = "Admin", IsDeleted = false},
                new TimeSlot { Id = 2, StartTime = new TimeOnly(10, 0), EndTime = new TimeOnly(11, 0), CreatedAt = DateTime.Now, CreatedBy = "Admin", IsDeleted = false },
                new TimeSlot { Id = 3, StartTime = new TimeOnly(11, 0), EndTime = new TimeOnly(12, 0), CreatedAt = DateTime.Now, CreatedBy = "Admin", IsDeleted = false },
                new TimeSlot { Id = 4, StartTime = new TimeOnly(12, 0), EndTime = new TimeOnly(13, 0), CreatedAt = DateTime.Now, CreatedBy = "Admin", IsDeleted = false },
                new TimeSlot { Id = 5, StartTime = new TimeOnly(13, 0), EndTime = new TimeOnly(14, 0), CreatedAt = DateTime.Now, CreatedBy = "Admin", IsDeleted = false },
                new TimeSlot { Id = 6, StartTime = new TimeOnly(14, 0), EndTime = new TimeOnly(15, 0), CreatedAt = DateTime.Now, CreatedBy = "Admin", IsDeleted = false },
                new TimeSlot { Id = 7, StartTime = new TimeOnly(15, 0), EndTime = new TimeOnly(16, 0), CreatedAt = DateTime.Now, CreatedBy = "Admin", IsDeleted = false },
                new TimeSlot { Id = 8, StartTime = new TimeOnly(16, 0), EndTime = new TimeOnly(17, 0), CreatedAt = DateTime.Now, CreatedBy = "Admin", IsDeleted = false },
                new TimeSlot { Id = 9, StartTime = new TimeOnly(17, 0), EndTime = new TimeOnly(18, 0), CreatedAt = DateTime.Now, CreatedBy = "Admin", IsDeleted = false }
            );
        }
    }

}
