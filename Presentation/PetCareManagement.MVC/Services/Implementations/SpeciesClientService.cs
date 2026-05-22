using PetCareManagement.MVC.Exceptions;
using PetCareManagement.MVC.Models;
using PetCareManagement.MVC.Services.Interfaces;
using PetCareManagement.MVC.ViewModels;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace PetCareManagement.MVC.Services.Implementations
{
    public class SpeciesClientService : ISpeciesClientService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _contextAccessor;

        public SpeciesClientService(IHttpClientFactory factory, IHttpContextAccessor contextAccessor)
        {
            _httpClient = factory.CreateClient("Api");
            _contextAccessor = contextAccessor;
            _attachToken();
        }

        private void _attachToken()
        {
            var token = _contextAccessor.HttpContext?.Request.Cookies["token"];
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        private async Task _handleErrorAsync(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
                return;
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

        public async Task CreateAsync(SpeciesCreateVM vm)
        {
            var content = new MultipartFormDataContent
            {
                { new StringContent(vm.Name), nameof(vm.Name) }
            };

            if (vm.PetIcon is not null)
            {
                var streamContent = new StreamContent(vm.PetIcon.OpenReadStream());
                streamContent.Headers.ContentType =
                    new MediaTypeHeaderValue(vm.PetIcon.ContentType);
                content.Add(streamContent, nameof(vm.PetIcon), vm.PetIcon.FileName);
            }

            var response = await _httpClient.PostAsync("petspecies", content);
            await _handleErrorAsync(response);
        }

        public async Task<List<SpeciesListVM>> GetAllArchivedAsync(int page = 1, int take = 10)
        {
            var response = await _httpClient.GetAsync($"petspecies/archived?page={page}&take={take}");
            await _handleErrorAsync(response);
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<SpeciesListVM>>(json, _jsonOptions())!;
        }

        public async Task<List<SpeciesListVM>> GetAllAsync(int page = 1, int take = 10)
        {
            var response = await _httpClient.GetAsync($"petspecies?page={page}&take={take}");
            await _handleErrorAsync(response);
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<SpeciesListVM>>(json, _jsonOptions())!;
        }

        public async Task<SpeciesDetailsVM> GetByIdAsync(long id)
        {
            var response = await _httpClient.GetAsync($"petspecies/{id}");
            await _handleErrorAsync(response);
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<SpeciesDetailsVM>(json, _jsonOptions())!;
        }

        public async Task RestoreAsync(long id)
        {
            var response = await _httpClient.PatchAsync($"petspecies/{id}/restore", null);
            await _handleErrorAsync(response);
        }

        public async Task SoftDeleteAsync(long id)
        {
            var response = await _httpClient.DeleteAsync($"petspecies/{id}/soft");
            await _handleErrorAsync(response);
        }

        public async Task UpdateAsync(SpeciesEditVM vm)
        {
            var content = new MultipartFormDataContent
            {
                { new StringContent(vm.Name), nameof(vm.Name) }
            };

            if (vm.NewPetIcon is not null)
            {
                var streamContent = new StreamContent(vm.NewPetIcon.OpenReadStream());
                streamContent.Headers.ContentType =
                    new MediaTypeHeaderValue(vm.NewPetIcon.ContentType);
                content.Add(streamContent, nameof(vm.NewPetIcon), vm.NewPetIcon.FileName);
            }

            var response = await _httpClient.PutAsync($"petspecies/{vm.Id}", content);
            await _handleErrorAsync(response);
        }

    }
}
