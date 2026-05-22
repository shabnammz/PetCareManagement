namespace PetCareManagement.MVC.ViewModels
{
    public class CategoryDetailsVM
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public ICollection<ProductListVM> Products { get; set; }
    }
}
