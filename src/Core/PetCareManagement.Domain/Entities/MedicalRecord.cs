using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Domain.Entities
{
    public class MedicalRecord : BaseEntity
    {
        public DateTime RecordDate { get; set; }
        public string Diagnosis { get; set; }
        public string Treatment { get; set; }
        public string Notes { get; set; }
        public DateTime? NextCheckupDate { get; set; }

        //relational
        public long ServiceProviderId { get; set; }
        public ServiceProvider ServiceProvider { get; set; }
        public long PetId { get; set; }
        public Pet Pet { get; set; }    
    }
}
