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
    public class PlanServiceConfiguration : IEntityTypeConfiguration<PlanService>
    {
        public void Configure(EntityTypeBuilder<PlanService> builder)
        {
            builder.HasKey(ps => new { ps.PlanId, ps.ServiceId });

            builder.HasOne(ps => ps.Plan)
                .WithMany(p => p.PlanServices)
                .HasForeignKey(ps => ps.PlanId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ps => ps.Service)
                .WithMany(s => s.PlanServices)
                .HasForeignKey(ps => ps.ServiceId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
