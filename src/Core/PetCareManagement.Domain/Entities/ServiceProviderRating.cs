using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Domain.Entities
{
    public class ServiceProviderRating:BaseEntity
    {
        public string? Comment { get; set; }
        public int RatingValue { get; set; }
        public DateTime RatedAt { get; set; }

        //relational
        public long ServiceProviderId { get; set; }
        public ServiceProvider ServiceProvider { get; set; }
        public long CustomerId { get; set; }
        public Customer Customer { get; set; }
    }
}
