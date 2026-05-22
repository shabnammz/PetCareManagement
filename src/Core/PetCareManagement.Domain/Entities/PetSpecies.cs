using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Domain.Entities
{
    public class PetSpecies :SoftDeletableBaseEntity
    {
        public string Name { get; set; }
        public string? PetIcon { get; set; }

        //relational
        public ICollection<Pet>? Pets { get; set; }
        public ICollection<PetBreed>? PetBreeds { get; set; }
        public ICollection<Product>? Products { get; set; }
    }
}
