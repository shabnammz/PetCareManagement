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
    public class AdoptionRequestConfiguration : IEntityTypeConfiguration<AdoptionRequest>
    {
        public void Configure(EntityTypeBuilder<AdoptionRequest> builder)
        {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.RequestDate)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");;

            builder.Property(a => a.Status)
                .IsRequired()
                .HasConversion<int>()
                .HasDefaultValue(AdoptionStatus.Pending);

            builder.Property(a => a.Message)
                .HasMaxLength(512);

            builder.Property(a => a.AdminNotes)
                .HasMaxLength(512);

            builder.Property(a => a.RejectionReason)  
                .HasMaxLength(512);

            builder.HasOne(a => a.Pet)
                .WithMany(p => p.AdoptionRequests)
                .HasForeignKey(a => a.PetId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(a => a.Customer)
                .WithMany(c=>c.AdoptionRequests)
                .HasForeignKey(a => a.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(a => new { a.PetId, a.CustomerId });


        }
    }
}
