using Microsoft.AspNetCore.Identity;
using PetCareManagement.Application.Interfaces.Services;
using PetCareManagement.Domain.Entities;
using PetCareManagement.Domain.Entities.Enums;

namespace PetCareManagement.Persistence.Implementations.Services
{
    public class RoleService : IRoleService
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<AppUser> _userManager;

        public RoleService(RoleManager<IdentityRole> roleManager, UserManager<AppUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public async Task SeedRolesAsync()
        {
            foreach (var roleName in Enum.GetNames(typeof(Role)))
            {
                if (!await _roleManager.RoleExistsAsync(roleName))
                {
                    await _roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }
        }
        
        public async Task<IdentityResult> AssignRoleAsync(AppUser user, Role role)
        {

            return await _userManager.AddToRoleAsync(user, role.ToString());
        }

        public async Task<IList<string>> GetRolesAsync(AppUser user)
        {
            return await _userManager.GetRolesAsync(user);
        }

        public async Task<bool> IsInRoleAsync(AppUser user, Role role)
        {
            return await _userManager.IsInRoleAsync(user, role.ToString());
        }
    }
}
