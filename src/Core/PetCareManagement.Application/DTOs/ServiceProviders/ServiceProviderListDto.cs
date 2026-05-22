using PetCareManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs.ServiceProviders
{
    public record ServiceProviderListDto(
        long Id,
        string AppUserId,
        string ProviderName,
        int ExperienceYears,
        ServiceProviderType ProviderType,
        string? Info,
        double AverageRating,
        int TotalRating);
}
