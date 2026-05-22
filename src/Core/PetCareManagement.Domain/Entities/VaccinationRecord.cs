using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Domain.Entities
{
    public class VaccinationRecord: BaseEntity
    {
        public string VaccineName { get; set; }
        public DateTime VaccinationDate { get; set; }
        public DateTime? NextDoseDate { get; set; }
        public string Notes { get; set; }

        //relational
        public long ServiceProviderId { get; set; }
        public ServiceProvider ServiceProvider { get; set; }
        public long PetId { get; set; }
        public Pet Pet { get; set; }
    }
}
