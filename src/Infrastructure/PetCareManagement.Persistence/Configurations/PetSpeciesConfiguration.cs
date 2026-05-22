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
    internal class PetSpeciesConfiguration : IEntityTypeConfiguration<PetSpecies>
    {
        public void Configure(EntityTypeBuilder<PetSpecies> builder)
        {
            builder.HasKey(ps => ps.Id);

            builder.Property(ps => ps.Name)
                .IsRequired()
                .HasMaxLength(35);

            builder.Property(ps => ps.PetIcon)
                .IsRequired(false)
                .HasMaxLength(512);

            builder.Property(ps => ps.CreatedAt)
                .IsRequired();

            builder.Property(ps => ps.CreatedBy)
                .HasMaxLength(50)
                .HasDefaultValue("Admin");

            builder.Property(ps => ps.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);


            builder.HasData(
                new PetSpecies { Id = 1, Name = "Dog", CreatedAt = DateTime.Now, IsDeleted = false },
                new PetSpecies { Id = 2, Name = "Cat", CreatedAt = DateTime.Now, IsDeleted = false },
                new PetSpecies { Id = 3, Name = "Bird", CreatedAt = DateTime.Now, IsDeleted = false },
                new PetSpecies { Id = 4, Name = "Rabbit", CreatedAt = DateTime.Now, IsDeleted = false },
                new PetSpecies { Id = 5, Name = "Fish", CreatedAt = DateTime.Now, IsDeleted = false },
                new PetSpecies { Id = 6, Name = "Hamster", CreatedAt = DateTime.Now, IsDeleted = false },
                new PetSpecies { Id = 7, Name = "Turtoise", CreatedAt = DateTime.Now, IsDeleted = false },
                new PetSpecies { Id = 8, Name = "Other", CreatedAt = DateTime.Now, IsDeleted = false }
            );
        }
    }
}
