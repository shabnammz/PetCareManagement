namespace PetCareManagement.MVC.ViewModels
{
    public class RegistrationCodeIndexVM
    {
        public List<RegistrationCodeListVM> Codes { get; set; } = new();
        public int CurrentPage { get; set; }
        public int Take { get; set; }
        public bool? IsUsed { get; set; }
        public bool HasNextPage { get; set; }
        public bool HasPreviousPage => CurrentPage > 1;
    }
}
