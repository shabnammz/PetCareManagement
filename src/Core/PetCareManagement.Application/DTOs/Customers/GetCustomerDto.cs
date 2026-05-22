using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs
{
    public record GetCustomerDto(
        long Id,
        string Name,
        string Surname,
        string PhoneNumber,
        string? Email,
        DateTime CreatedAt,
        DateTime? UpdatedAt,
        ICollection<GetAppointmentInCustomerDto>? Appointments);
}
