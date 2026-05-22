using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Domain.Entities
{
    public class PlanService
    {

        public long PlanId { get; set; }
        public Plan Plan { get; set; } = null!;

        public long ServiceId { get; set; }
        public Service Service { get; set; } = null!;
    }
}
