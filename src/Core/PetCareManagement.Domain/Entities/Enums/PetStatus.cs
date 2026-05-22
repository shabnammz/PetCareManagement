using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Domain.Entities
{
    public enum PetStatus
    {
        Available =1,
        Reserved =2,
        Adopted =3,
        UnderMedicalCare =4
    }
}
