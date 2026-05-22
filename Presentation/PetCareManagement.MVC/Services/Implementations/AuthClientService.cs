using PetCareManagement.Application.DTOs.AuthDto;
using PetCareManagement.MVC.Exceptions;
using PetCareManagement.MVC.Services.Interfaces;
using PetCareManagement.MVC.ViewModels.Auth;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace PetCareManagement.MVC.Services.Implementations
{
    public class AuthClientService : IAuthClientService
    {
        private readonly HttpClient _httpClient;

        public AuthClientService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<TokenResponseDto> LoginAsync(LoginVM model)
        {
            var dto = new LoginDto { Email = model.Email, Password = model.Password };
            var response = await _httpClient.PostAsJsonAsync("auths/login", dto);
            await HandleErrorAsync(response);
            return (await response.Content.ReadFromJsonAsync<TokenResponseDto>())!;
        }

        public async Task RegisterCustomerAsync(RegisterCustomerVM model)
        {
            using var content = BuildMultipart(new()
            {
                ["Name"] = model.Name,
                ["Surname"] = model.Surname,
                ["Email"] = model.Email,
                ["UserName"] = model.UserName,
                ["PhoneNumber"] = model.PhoneNumber,
                ["Password"] = model.Password,
                ["ConfirmPassword"] = model.ConfirmPassword,
                ["Gender"] = ((int)model.Gender).ToString(),
                ["Age"] = model.Age.ToString()
            }, model.Image);

            var response = await _httpClient.PostAsync("auths/register/customer", content);
            await HandleErrorAsync(response);
        }

        public async Task RegisterServiceProviderAsync(RegisterServiceProviderVM model)
        {
            using var content = BuildMultipart(new()
            {
                ["Name"] = model.Name,
                ["Surname"] = model.Surname,
                ["Email"] = model.Email,
                ["UserName"] = model.UserName,
                ["PhoneNumber"] = model.PhoneNumber,
                ["Password"] = model.Password,
                ["ConfirmPassword"] = model.ConfirmPassword,
                ["Gender"] = ((int)model.Gender).ToString(),
                ["Age"] = model.Age.ToString(),
                ["RegistrationCode"] = model.RegistrationCode,
                ["ExperienceYears"] = model.ExperienceYears.ToString(),
                ["ProviderType"] = ((int)model.ProviderType).ToString(),
                ["Info"] = model.Info ?? string.Empty
            }, model.Image);

            var response = await _httpClient.PostAsync("auths/register/service-provider", content);
            await HandleErrorAsync(response);
        }

        public async Task ConfirmEmailAsync(ConfirmEmailVM model)
        {
            var dto = new ConfirmEmailDto { Email = model.Email, Token = model.Token };
            var response = await _httpClient.PostAsJsonAsync("auths/confirm-email", dto);
            await HandleErrorAsync(response);
        }

        public async Task ForgotPasswordAsync(ForgotPasswordVM model)
        {
            var dto = new ForgotPasswordDto { Email = model.Email };
            var response = await _httpClient.PostAsJsonAsync("auths/forgot-password", dto);
            await HandleErrorAsync(response);
        }

       public async Task ResetPasswordAsync(ResetPasswordVM model)
        {
            var dto = new ResetPasswordDto
            {
                Email = model.Email,
                Token = model.Token,
                NewPassword = model.NewPassword,
                ConfirmPassword = model.ConfirmPassword
            };
            var response = await _httpClient.PostAsJsonAsync("auths/reset-password", dto);
            await HandleErrorAsync(response);
        }

        public async Task LogoutAsync()
        {
            var response = await _httpClient.PostAsync("auths/logout", null);
            await HandleErrorAsync(response);
        }

       private static MultipartFormDataContent BuildMultipart( Dictionary<string, string> fields, IFormFile? image = null)
       {
            var content = new MultipartFormDataContent();

            foreach (var (key, value) in fields)
                content.Add(new StringContent(value), key);

            if (image is not null)
            {
                var stream = image.OpenReadStream();
                var fileContent = new StreamContent(stream);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(image.ContentType);
                content.Add(fileContent, "Image", image.FileName);
            }

            return content;
       }

        private static async Task HandleErrorAsync(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode) return;

            var raw = await response.Content.ReadAsStringAsync();
            var message = "An unexpected error occurred.";

            try
            {
                var root = JsonDocument.Parse(raw).RootElement;

                if (root.TryGetProperty("message", out var msg))
                    message = msg.GetString() ?? message;
                else if (root.TryGetProperty("error", out var err))
                    message = err.GetString() ?? message;
                else if (root.TryGetProperty("errors", out var errors))
                {
                    var list = new List<string>();
                    foreach (var field in errors.EnumerateObject())
                        foreach (var e in field.Value.EnumerateArray())
                            list.Add(e.GetString() ?? "");
                    if (list.Count > 0) message = string.Join("; ", list);
                }
            }
            catch { }

            throw response.StatusCode switch
            {
                HttpStatusCode.NotFound => new NotFoundException(message),
                HttpStatusCode.Conflict => new AlreadyExistsException(message),
                HttpStatusCode.BadRequest => new BadRequestException(message),
                HttpStatusCode.Forbidden => new ForbiddenException(message),
                HttpStatusCode.Unauthorized => new UnauthorizedAccessException(message),
                _ => new InvalidOperationException(message)
            };
        }
    }
}
