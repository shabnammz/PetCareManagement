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
    public class ServiceProviderRatingConfiguration : IEntityTypeConfiguration<ServiceProviderRating>
    {
        public void Configure(EntityTypeBuilder<ServiceProviderRating> builder)
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.RatingValue)
                .IsRequired();

            builder.ToTable(t => t
            .HasCheckConstraint("CK_ServiceProviderRating_Value", 
            "[RatingValue] >= 1 AND [RatingValue] <= 5"));

            builder.Property(r => r.Comment)
                .HasMaxLength(500);

            builder.Property(r => r.RatedAt)

                .IsRequired();

            builder.HasOne(r => r.ServiceProvider)
                .WithMany(sp => sp.ServiceProviderRatings)
                .HasForeignKey(r => r.ServiceProviderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(r => r.Customer)
                .WithMany(c => c.ServiceProviderRatings)                                                         
                .HasForeignKey(r => r.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
           

            builder.HasIndex(r => new { r.ServiceProviderId, r.CustomerId }).IsUnique();



        }

    }
}
