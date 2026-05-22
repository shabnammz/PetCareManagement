using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs
{
    public class GetProductListDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public long CategoryId { get; set; }
        public string CategoryName { get; set; }
        public long? SpeciesId { get; set; }
        public string? SpeciesName { get; set; }
        public string MainImage { get; set; }
    }
}
