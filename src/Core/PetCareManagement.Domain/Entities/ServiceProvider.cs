namespace PetCareManagement.Domain.Entities
{
    public class ServiceProvider:SoftDeletableBaseEntity
    {
        public string AppUserId { get; set; }
        public AppUser AppUser { get; set; }
        public string RegistrationCodeUsed { get; set; }
        public int ExperienceYears { get; set; }
        public ServiceProviderType ProviderType { get; set; }
        public string? Info { get; set; }
        public double AverageRating => ServiceProviderRatings != null && ServiceProviderRatings.Any() ?
            ServiceProviderRatings.Average(r => r.RatingValue) : 0;
        public int TotalRating => ServiceProviderRatings?.Count ?? 0;

        //relational
        public RegistrationCode? RegistrationCode { get; set; }
        public ICollection<ServiceProviderTimeSlot>? ServiceProviderTimeSlots { get; set; }
        public ICollection<Appointment>? Appointments { get; set; }
        public ICollection<MedicalRecord>? MedicalRecords { get; set; }
        public ICollection<VaccinationRecord>? VaccinationRecords { get; set; }
        public ICollection<ServiceProviderRating>? ServiceProviderRatings { get; set; }

        public ServiceProvider()
        {
            
        }
    }
}
