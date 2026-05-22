using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs
{
    public record GetTimeSlotInAppointmentDto(
        long Id,
        TimeOnly StartTime,
        TimeOnly EndTime,
        string DisplayName);
}
