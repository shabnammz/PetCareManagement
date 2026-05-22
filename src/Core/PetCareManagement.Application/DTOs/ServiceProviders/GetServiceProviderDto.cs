using PetCareManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs
{
    public record GetServiceProviderDto(
        long Id,
        string AppUserId,
        int ExperienceYears,
        ServiceProviderType ProviderType,
        string? Info,
        double AverageRating,
        int TotalRating,
        DateTime CreatedAt,
        DateTime? UpdatedAt);
}
