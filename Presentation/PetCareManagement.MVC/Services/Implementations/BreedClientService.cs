using PetCareManagement.MVC.Exceptions;
using PetCareManagement.MVC.Models;
using PetCareManagement.MVC.Services.Interfaces;
using PetCareManagement.MVC.ViewModels;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace PetCareManagement.MVC.Services.Implementations
{
    public class BreedClientService : IBreedClientService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _contextAccessor;

        public BreedClientService(IHttpClientFactory factory, IHttpContextAccessor contextAccessor)
        {
            _httpClient = factory.CreateClient("Api");
            _contextAccessor = contextAccessor;
            _attachToken();
        }

        private void _attachToken()
        {
            var token = _contextAccessor.HttpContext?.Request.Cookies["token"];
            if (!string.IsNullOrEmpty(token))
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
        }

        private async Task _handleErrorAsync(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode) return;
            var json = await response.Content.ReadAsStringAsync();
            var errorObj = JsonSerializer.Deserialize<ApiErrorResponse>(json, _jsonOptions());
            var message = errorObj?.Error ?? "An unexpected error occurred.";
            throw response.StatusCode switch
            {
                HttpStatusCode.NotFound => new NotFoundException(message),
                HttpStatusCode.Conflict => new AlreadyExistsException(message),
                HttpStatusCode.BadRequest => new BadRequestException(message),
                HttpStatusCode.Forbidden => new ForbiddenException(message),
                _ => new Exception(message)
            };
        }

        private JsonSerializerOptions _jsonOptions() => new()
        {
            PropertyNameCaseInsensitive = true
        };
        public async Task CreateAsync(BreedCreateVM vm)
        {
            var json = JsonSerializer.Serialize(vm);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("petbreeds", content);
            await _handleErrorAsync(response);
        }

        public async Task DeleteAsync(long id)
        {
            var response = await _httpClient.DeleteAsync($"petbreeds/{id}");
            await _handleErrorAsync(response);
        }

        public async Task<List<BreedListVM>> GetAllAsync()
        {
            var response = await _httpClient.GetAsync("petbreeds");
            await _handleErrorAsync(response);
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<BreedListVM>>(json, _jsonOptions())!;
        }

        public async Task<BreedDetailsVM> GetByIdAsync(long id)
        {
            var response = await _httpClient.GetAsync($"petbreeds/{id}");
            await _handleErrorAsync(response);
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<BreedDetailsVM>(json, _jsonOptions())!;
        }

        public async Task UpdateAsync(BreedEditVM vm)
        {
            var json = JsonSerializer.Serialize(vm);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"petbreeds/{vm.Id}", content);
            await _handleErrorAsync(response);
        }
    }
}
