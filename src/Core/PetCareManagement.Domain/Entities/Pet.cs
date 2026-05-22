using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Domain.Entities
{
    public class Pet : SoftDeletableBaseEntity
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public bool Gender { get; set; }
        public string Description { get; set; }
        public string? Image { get; set; }
        public double Weight { get; set; }
        public bool IsVaccinated { get; set; }
        public bool IsNeutered { get; set; }
        public PetStatus PetStatus { get; set; }



        //relational
        public long PetSpeciesId { get; set; }
        public PetSpecies PetSpecies { get; set; }
        public long? PetBreedId { get; set; }
        public PetBreed? PetBreed { get; set; }
        public long? CurrentOwnerId { get; set; }
        public Customer? CurrentOwner { get; set; }
        public ICollection<AdoptionRequest>? AdoptionRequests { get; set; }
        public ICollection<MedicalRecord>? MedicalRecords { get; set; }
        public ICollection<VaccinationRecord>? Vaccinations { get; set; }
    }
}
