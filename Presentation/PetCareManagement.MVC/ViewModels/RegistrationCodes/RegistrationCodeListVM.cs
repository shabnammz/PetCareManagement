namespace PetCareManagement.MVC.ViewModels
{
    public class RegistrationCodeListVM
    {
        public long Id { get; set; }
        public string Code { get; set; }
        public bool IsUsed { get; set; }
        public string? UsedByName { get; set; }
        public DateTime? UsedAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
