namespace PetCareManagement.MVC.ViewModels
{
    public class CategoryIndexVM
    {
        public List<CategoryItemVM> Categories { get; set; } = new();
        public int CurrentPage { get; set; }
        public int Take { get; set; }
        public bool IsArchived { get; set; }
        public bool HasNextPage { get; set; }
        public bool HasPreviousPage => CurrentPage > 1;
    }
}
