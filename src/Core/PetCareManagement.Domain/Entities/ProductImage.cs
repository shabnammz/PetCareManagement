using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Domain.Entities
{
    public class ProductImage : BaseEntity
    {
        public string ImageName { get; set; }
        public bool IsPrimary { get; set; }

        //relational
        public long ProductId { get; set; }
        public Product Product { get; set; }
    }
}
