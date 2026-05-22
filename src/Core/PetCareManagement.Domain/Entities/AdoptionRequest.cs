using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Domain.Entities
{
    public class AdoptionRequest : BaseEntity
    {
        public DateTime RequestDate { get; set; }
        public AdoptionStatus Status { get; set; }
        public string? Message { get; set; }
        public string? AdminNotes { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public DateTime? RejectionDate { get; set; }
        public string? RejectionReason { get; set; }

        //relational
        public long PetId { get; set; }
        public Pet Pet { get; set; }
        public long CustomerId { get; set; }
        public Customer Customer { get; set; }
    }
}
