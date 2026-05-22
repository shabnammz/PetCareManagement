namespace PetCareManagement.MVC.ViewModels.Auth
{
    public class AuthPageVM
    {
        public LoginVM LoginVM { get; set; } = new();
        public RegisterCustomerVM RegisterCustomerVM { get; set; } = new();
        public RegisterServiceProviderVM RegisterServiceProviderVM { get; set; } = new();
    }
}
