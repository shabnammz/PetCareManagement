using Microsoft.AspNetCore.Http;
using PetCareManagement.Domain.Entities.Enums;

namespace PetCareManagement.Application.DTOs
{
    public class RegisterAdminDto
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public Gender Gender { get; set; }
        public int Age { get; set; }
        public IFormFile? Image { get; set; }
    }
}
