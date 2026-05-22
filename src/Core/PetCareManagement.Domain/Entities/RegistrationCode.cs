using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Domain.Entities
{
    public class RegistrationCode : BaseEntity
    {
        public string Code { get; set; }
        public bool IsUsed { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UsedAt { get; set; }
        public long? UsedByServiceProviderId { get; set; }

        // relational
        public ServiceProvider? ServiceProvider { get; set; }

    }
}
