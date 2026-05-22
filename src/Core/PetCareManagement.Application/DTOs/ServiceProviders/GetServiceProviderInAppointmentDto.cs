using PetCareManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs
{
    public record GetServiceProviderInAppointmentDto(
        long Id,
        int ExperienceYears,
        ServiceProviderType ProviderType,
        string? Info,
        double? AverageRating);
}
