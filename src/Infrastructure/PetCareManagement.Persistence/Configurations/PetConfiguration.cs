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
    internal class PetConfiguration : IEntityTypeConfiguration<Pet>
    {
        public void Configure(EntityTypeBuilder<Pet> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(p => p.Age)
                .IsRequired();

            builder.Property(p => p.Gender)
                .IsRequired();

            builder.Property(p => p.Description)
                .HasMaxLength(1024);

            builder.Property(p => p.Image)
                .IsRequired(false)
                .HasMaxLength(512);

            builder.Property(p => p.Weight)
                .IsRequired();

            builder.Property(p => p.IsVaccinated)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(p => p.IsNeutered)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(p => p.PetStatus)
                .IsRequired()
                .HasConversion<int>()
                .HasDefaultValue(PetStatus.Available);


            builder.Property(p => p.CreatedAt)
                .IsRequired();

            builder.Property(p => p.CreatedBy)
                .HasMaxLength(100)
                .HasDefaultValue("Admin");

            builder.Property(p => p.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);


            builder.HasOne(p => p.PetSpecies)
                .WithMany(ps => ps.Pets)
                .HasForeignKey(p => p.PetSpeciesId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasOne(p => p.PetBreed)
                .WithMany(pb => pb.Pets)
                .HasForeignKey(p => p.PetBreedId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(p => p.CurrentOwner)
                .WithMany(c => c.Pets)
                .HasForeignKey(p => p.CurrentOwnerId)
                .OnDelete(DeleteBehavior.SetNull);


        }
    }
}
