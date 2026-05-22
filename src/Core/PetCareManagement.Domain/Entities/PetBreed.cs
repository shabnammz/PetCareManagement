using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Domain.Entities
{
    public class PetBreed : SoftDeletableBaseEntity
    {
        public string Name { get; set; }

        //relational
        public long PetSpeciesId { get; set; }
        public PetSpecies PetSpecies { get; set; }
        public ICollection<Pet>? Pets { get; set; }
    }
}
