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
    public class PetBreedConfiguration : IEntityTypeConfiguration<PetBreed>
    {
        public void Configure(EntityTypeBuilder<PetBreed> builder)
        {
            builder.HasKey(b => b.Id);

            builder.Property(b => b.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(b => b.CreatedAt)
                .IsRequired();

            builder.Property(b => b.CreatedBy)
                .HasMaxLength(100)
                .HasDefaultValue("Admin");

            builder.Property(b => b.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);


            builder.HasIndex(b => b.PetSpeciesId);

            builder.HasOne(b => b.PetSpecies)
                .WithMany(ps => ps.PetBreeds)
                .HasForeignKey(b => b.PetSpeciesId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(b => new { b.PetSpeciesId, b.Name }).IsUnique();

            builder.HasData(
                new PetBreed { Id = 1, PetSpeciesId = 1, Name = "Golden Retriever", CreatedAt = DateTime.Now, IsDeleted = false },
                new PetBreed { Id = 2, PetSpeciesId = 1, Name = "German Shepherd", CreatedAt = DateTime.Now, IsDeleted = false },
                new PetBreed { Id = 3, PetSpeciesId = 1, Name = "Bulldog", CreatedAt = DateTime.Now, IsDeleted = false },
                new PetBreed { Id = 4, PetSpeciesId = 1, Name = "Poodle", CreatedAt = DateTime.Now, IsDeleted = false },
                new PetBreed { Id = 5, PetSpeciesId = 1, Name = "Labrador Retriever", CreatedAt = DateTime.Now, IsDeleted = false },
                new PetBreed { Id = 6, PetSpeciesId = 1, Name = "Beagle", CreatedAt = DateTime.Now, IsDeleted = false },
                new PetBreed { Id = 7, PetSpeciesId = 1, Name = "Mixed Breed", CreatedAt = DateTime.Now, IsDeleted = false },

                new PetBreed { Id = 8, PetSpeciesId = 2, Name = "Persian", CreatedAt = DateTime.Now, IsDeleted = false },
                new PetBreed { Id = 9, PetSpeciesId = 2, Name = "Siamese", CreatedAt = DateTime.Now, IsDeleted = false },
                new PetBreed { Id = 10, PetSpeciesId = 2, Name = "British Shorthair", CreatedAt = DateTime.Now, IsDeleted = false },
                new PetBreed { Id = 11, PetSpeciesId = 2, Name = "Maine Coon", CreatedAt = DateTime.Now, IsDeleted = false },
                new PetBreed { Id = 12, PetSpeciesId = 2, Name = "Ragdoll", CreatedAt = DateTime.Now, IsDeleted = false },
                new PetBreed { Id = 13, PetSpeciesId = 2, Name = "Scottish Fold", CreatedAt = DateTime.Now, IsDeleted = false },
                new PetBreed { Id = 14, PetSpeciesId = 2, Name = "Mixed Breed", CreatedAt = DateTime.Now, IsDeleted = false },

                new PetBreed { Id = 15, PetSpeciesId = 3, Name = "Parrot", CreatedAt = DateTime.Now, IsDeleted = false },
                new PetBreed { Id = 16, PetSpeciesId = 3, Name = "Canary", CreatedAt = DateTime.Now, IsDeleted = false },
                new PetBreed { Id = 17, PetSpeciesId = 3, Name = "Budgerigar", CreatedAt = DateTime.Now, IsDeleted = false },
                new PetBreed { Id = 18, PetSpeciesId = 3, Name = "Cockatiel", CreatedAt = DateTime.Now, IsDeleted = false },

                new PetBreed { Id = 19, PetSpeciesId = 4, Name = "Holland Lop", CreatedAt = DateTime.Now, IsDeleted = false },
                new PetBreed { Id = 20, PetSpeciesId = 4, Name = "Netherland Dwarf", CreatedAt = DateTime.Now, IsDeleted = false },
                new PetBreed { Id = 21, PetSpeciesId = 4, Name = "Mini Rex", CreatedAt = DateTime.Now, IsDeleted = false },

                new PetBreed { Id = 22, PetSpeciesId = 5, Name = "Unknown", CreatedAt = DateTime.Now, IsDeleted = false },
                new PetBreed { Id = 23, PetSpeciesId = 6, Name = "Unknown", CreatedAt = DateTime.Now, IsDeleted = false },
                new PetBreed { Id = 24, PetSpeciesId = 7, Name = "Unknown", CreatedAt = DateTime.Now, IsDeleted = false }
            );
        }
    }
}
