namespace PetCareManagement.Domain.Entities
{
    public class Category : SoftDeletableBaseEntity
    {
        public string Name { get; set; }

        //ralational
        public ICollection<Product>? Products { get; set; }
    }
}
