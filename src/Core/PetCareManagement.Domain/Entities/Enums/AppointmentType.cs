using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Domain.Entities
{
    public enum AppointmentType
    {
        CheckUp = 1,
        Vaccination = 2,
        Grooming = 3,
        PetSitting = 4,
        Emergency = 5
    }
}
