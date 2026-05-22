using Microsoft.AspNetCore.Http;
using PetCareManagement.Domain.Entities;
using PetCareManagement.Domain.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs.AuthDto
{
    public class RegisterServiceProviderDto
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public Gender Gender { get; set; }
        public int Age { get; set; }
        public IFormFile? Image { get; set; }
        public string RegistrationCode { get; set; }
        public int ExperienceYears { get; set; }
        public ServiceProviderType ProviderType { get; set; }
        public string? Info { get; set; }
    }
}
