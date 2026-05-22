using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Domain.Entities
{
    public enum AdoptionStatus
    {
        Pending =1,
        UnderReview =2,
        Approved =3,
        Rejected =4,
        Cancelled =5
    }
}
