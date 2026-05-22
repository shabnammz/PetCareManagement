using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Domain.Entities
{
    public class Product : SoftDeletableBaseEntity
    {
        public string Name { get; set; }
        public decimal Price { get; set; }  
        public string Description { get; set; }
        public int Stock { get; set; }
        public string SKU { get; set; }


        //relational
        public long CategoryId { get; set; }
        public Category Category { get; set; }  
        public long? SpeciesId { get; set; }
        public PetSpecies? PetSpecies { get; set; }
        public ICollection<ProductImage>? ProductImages { get; set; }   
    }
}
