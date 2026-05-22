namespace PetCareManagement.MVC.ViewModels
{
    public class SpeciesDetailsVM
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string? PetIcon { get; set; }
        public DateTime CreatedAt { get; set; }
        public int PetCount { get; set; }
        public int BreedCount { get; set; }
        public int ProductCount { get; set; }
    }
}
