using PetCareManagement.Application.DTOs;
using PetCareManagement.Application.DTOs.AuthDto;
using PetCareManagement.Domain.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<TokenResponseDto> RegisterAdminAsync(RegisterAdminDto dto);
        Task RegisterCustomerAsync(RegisterCustomerDto dto);
        Task RegisterServiceProviderAsync(RegisterServiceProviderDto dto);
        Task<TokenResponseDto> LoginAsync(LoginDto dto);
        Task<string> LogoutAsync();
        Task ForgotPasswordAsync(ForgotPasswordDto dto);
        Task ResetPasswordAsync(ResetPasswordDto dto);
        Task ConfirmEmailAsync(ConfirmEmailDto dto);

    }
}
