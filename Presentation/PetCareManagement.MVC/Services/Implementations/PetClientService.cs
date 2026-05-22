using PetCareManagement.MVC.Exceptions;
using PetCareManagement.MVC.Models;
using PetCareManagement.MVC.Services.Interfaces;
using PetCareManagement.MVC.ViewModels;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace PetCareManagement.MVC.Services.Implementations
{
    public class PetClientService : IPetClientService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _contextAccessor;

        public PetClientService(IHttpClientFactory factory, IHttpContextAccessor contextAccessor)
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
        public async Task CreateAsync(PetCreateVM vm)
        {
            var content = new MultipartFormDataContent
            {
                { new StringContent(vm.Name), nameof(vm.Name)},
                { new StringContent(vm.Age.ToString()), nameof(vm.Age)},
                { new StringContent(vm.Gender.ToString()), nameof(vm.Gender)},
                { new StringContent(vm.Description ?? ""),nameof(vm.Description)},
                { new StringContent(vm.Weight.ToString()), nameof(vm.Weight)},
                { new StringContent(vm.IsVaccinated.ToString()), nameof(vm.IsVaccinated)},
                { new StringContent(vm.IsNeutered.ToString()), nameof(vm.IsNeutered)},
                { new StringContent(((int)vm.PetStatus).ToString()), nameof(vm.PetStatus)},
                { new StringContent(vm.PetSpeciesId.ToString()), nameof(vm.PetSpeciesId)}
            };

            if (vm.PetBreedId.HasValue)
                content.Add(new StringContent(vm.PetBreedId.Value.ToString()), nameof(vm.PetBreedId));

            if (vm.CurrentOwnerId.HasValue)
                content.Add(new StringContent(vm.CurrentOwnerId.Value.ToString()), nameof(vm.CurrentOwnerId));

            var imageStream = new StreamContent(vm.Image.OpenReadStream());
            imageStream.Headers.ContentType = new MediaTypeHeaderValue(vm.Image.ContentType);
            content.Add(imageStream, nameof(vm.Image), vm.Image.FileName);

            var response = await _httpClient.PostAsync("pets", content);
            await _handleErrorAsync(response);
        }

        public async Task DeleteAsync(long id)
        {
            var response = await _httpClient.DeleteAsync($"pets/{id}");
            await _handleErrorAsync(response);
        }

        public async Task<List<PetListVM>> GetAllAsync()
        {
            var response = await _httpClient.GetAsync("pets");
            await _handleErrorAsync(response);
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<PetListVM>>(json, _jsonOptions())!;
        }

        public async Task<PetDetailsVM> GetByIdAsync(long id)
        {
            var response = await _httpClient.GetAsync($"pets/{id}");
            await _handleErrorAsync(response);
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<PetDetailsVM>(json, _jsonOptions())!;
        }

        public async Task RestoreAsync(long id)
        {
            var response = await _httpClient.PatchAsync($"pets/{id}/restore", null);
            await _handleErrorAsync(response);
        }

        public async Task SoftDeleteAsync(long id)
        {
            var response = await _httpClient.DeleteAsync($"pets/{id}/soft");
            await _handleErrorAsync(response);
        }

        public async Task UpdateAsync(PetEditVM vm)
        {
            
            var content = new MultipartFormDataContent
            {
                { new StringContent(vm.Name), nameof(vm.Name)},
                { new StringContent(vm.Age.ToString()), nameof(vm.Age)},
                { new StringContent(vm.Gender.ToString()), nameof(vm.Gender)},
                { new StringContent(vm.Description ?? ""),nameof(vm.Description)},
                { new StringContent(vm.Weight.ToString()), nameof(vm.Weight)},
                { new StringContent(vm.IsVaccinated.ToString()), nameof(vm.IsVaccinated)},
                { new StringContent(vm.IsNeutered.ToString()), nameof(vm.IsNeutered)},
                { new StringContent(((int)vm.PetStatus).ToString()), nameof(vm.PetStatus)},
                { new StringContent(vm.PetSpeciesId.ToString()), nameof(vm.PetSpeciesId)}
            };

            if (vm.PetBreedId.HasValue)
                content.Add(new StringContent(vm.PetBreedId.Value.ToString()), nameof(vm.PetBreedId));

            if (vm.CurrentOwnerId.HasValue)
                content.Add(new StringContent(vm.CurrentOwnerId.Value.ToString()), nameof(vm.CurrentOwnerId));

            if (vm.Image is not null)
            {
                var imageStream = new StreamContent(vm.Image.OpenReadStream());
                imageStream.Headers.ContentType = new MediaTypeHeaderValue(vm.Image.ContentType);
                content.Add(imageStream, nameof(vm.Image), vm.Image.FileName);
            }

            var response = await _httpClient.PutAsync($"pets/{vm.Id}", content);
            await _handleErrorAsync(response);
        }

        public async Task<List<PetListVM>> GetAllArchivedAsync()
        {
            var response = await _httpClient.GetAsync("pets/archived");
            await _handleErrorAsync(response);
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<PetListVM>>(json, _jsonOptions())!;
        }
    }
}
