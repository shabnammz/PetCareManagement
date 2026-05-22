using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Domain.Entities
{
    public abstract class SoftDeletableBaseEntity: BaseEntityWithAudit
    {
        public bool IsDeleted { get; set; }
    }
}
