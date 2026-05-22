using Microsoft.AspNetCore.Identity;
using PetCareManagement.Domain.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Domain.Entities
{
    public class AppUser : IdentityUser
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Image { get; set; }
        public Gender Gender { get; set; }
        public int Age { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


        //relational
        public Customer? Customer { get; set; }
        public ServiceProvider? ServiceProvider { get; set; }
        public ICollection<Appointment>? Appointments { get; set; }
        public string? StripeCustomerId { get; set; }
        public ICollection<Subscription> Subscriptions { get; set; }
    }
}
