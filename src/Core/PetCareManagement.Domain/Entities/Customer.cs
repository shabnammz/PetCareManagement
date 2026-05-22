namespace PetCareManagement.Domain.Entities
{
    public class Customer:SoftDeletableBaseEntity
    {
        public string AppUserId { get; set; }
        public AppUser AppUser { get; set; }

        //relational
        public ICollection<Appointment>? Appointments { get; set; }
        public ICollection<Pet>? Pets { get; set; }
        public ICollection<AdoptionRequest>? AdoptionRequests { get; set; }
        public ICollection<ServiceProviderRating>? ServiceProviderRatings { get; set; }
    }
}
