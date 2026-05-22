using Microsoft.AspNetCore.Identity;
using PetCareManagement.Domain.Entities;
using PetCareManagement.Domain.Entities.Enums;

namespace PetCareManagement.Application.Interfaces.Services
{
    public interface IRoleService
    {
        Task SeedRolesAsync(); 
        Task<IdentityResult> AssignRoleAsync(AppUser user, Role role);
        Task<IList<string>> GetRolesAsync(AppUser user);
        Task<bool> IsInRoleAsync(AppUser user, Role role);
    }
}
