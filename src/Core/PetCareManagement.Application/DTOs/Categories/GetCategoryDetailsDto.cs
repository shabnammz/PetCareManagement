using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs
{
    public class GetCategoryDetailsDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = null!;
        public ICollection<GetProductInCategoryDto> Products { get; set; } 
    }
}
