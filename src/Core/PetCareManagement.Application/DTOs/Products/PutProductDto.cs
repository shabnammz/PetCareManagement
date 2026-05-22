using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs
{
    public class PutProductDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public int Stock { get; set; }
        public string SKU { get; set; }
        public long CategoryId { get; set; }
        public long? SpeciesId { get; set; }
        public IFormFile? MainPhoto { get; set; }
        public ICollection<IFormFile>? OtherPhotos { get; set; }
    }
}
