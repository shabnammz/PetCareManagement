namespace PetCareManagement.MVC.ViewModels
{
    public class ProductDetailsVM
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public int Stock { get; set; }
        public string SKU { get; set; }
        public long CategoryId { get; set; }
        public string CategoryName { get; set; }
        public long? SpeciesId { get; set; }
        public string? SpeciesName { get; set; }
        public string? MainImage { get; set; }
        public ICollection<ProductImageVM>? OtherImages { get; set; }
        public bool IsDeleted { get; set; }
    }
}
