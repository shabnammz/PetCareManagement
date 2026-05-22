namespace PetCareManagement.MVC.ViewModels
{
    public class PetIndexVM
    {
        public List<PetListVM> Pets { get; set; } = new();
        public bool IsArchived { get; set; }
    }
}
