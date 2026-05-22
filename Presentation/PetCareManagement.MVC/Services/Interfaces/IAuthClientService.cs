using PetCareManagement.Application.DTOs.AuthDto;
using PetCareManagement.MVC.ViewModels.Auth;

namespace PetCareManagement.MVC.Services.Interfaces
{
    public interface IAuthClientService
    {
        Task<TokenResponseDto> LoginAsync(LoginVM model);
        Task RegisterCustomerAsync(RegisterCustomerVM model);
        Task RegisterServiceProviderAsync(RegisterServiceProviderVM model);
        Task ConfirmEmailAsync(ConfirmEmailVM model);
        Task ForgotPasswordAsync(ForgotPasswordVM model);
        Task ResetPasswordAsync(ResetPasswordVM model);
        Task LogoutAsync();
    }
}
