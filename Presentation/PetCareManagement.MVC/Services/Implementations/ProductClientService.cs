using PetCareManagement.MVC.Exceptions;
using PetCareManagement.MVC.Models;
using PetCareManagement.MVC.Services.Interfaces;
using PetCareManagement.MVC.ViewModels;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace PetCareManagement.MVC.Services.Implementations
{
    public class ProductClientService : IProductClientService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _contextAccessor;

        public ProductClientService(IHttpClientFactory factory, IHttpContextAccessor contextAccessor)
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

        public async Task<List<ProductListVM>> GetAllAsync(int page = 1, int take = 10)
        {
            var response = await _httpClient.GetAsync($"products?page={page}&take={take}");
            await _handleErrorAsync(response);
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<ProductListVM>>(json, _jsonOptions())!;
        }

        public async Task<List<ProductListVM>> GetAllArchivedAsync(int page = 1, int take = 10)
        {
            var response = await _httpClient.GetAsync($"products/archived?page={page}&take={take}");
            await _handleErrorAsync(response);
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<ProductListVM>>(json, _jsonOptions())!;
        }

        public async Task<ProductDetailsVM> GetByIdAsync(long id)
        {
            var response = await _httpClient.GetAsync($"products/{id}");
            await _handleErrorAsync(response);
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ProductDetailsVM>(json, _jsonOptions())!;
        }

        public async Task CreateAsync(CreateProductVM vm)
        {
            var content = new MultipartFormDataContent
            {
                { new StringContent(vm.Name), nameof(vm.Name)},
                { new StringContent(vm.Price.ToString()), nameof(vm.Price)},
                { new StringContent(vm.Description ?? ""), nameof(vm.Description)},
                { new StringContent(vm.Stock.ToString()), nameof(vm.Stock)},
                { new StringContent(vm.SKU), nameof(vm.SKU)},
                { new StringContent(vm.CategoryId.ToString()), nameof(vm.CategoryId)}
            };

            if (vm.SpeciesId.HasValue)
                content.Add(new StringContent(vm.SpeciesId.Value.ToString()), nameof(vm.SpeciesId));

            var mainStream = new StreamContent(vm.MainPhoto.OpenReadStream());
            mainStream.Headers.ContentType = new MediaTypeHeaderValue(vm.MainPhoto.ContentType);
            content.Add(mainStream, nameof(vm.MainPhoto), vm.MainPhoto.FileName);

            if (vm.OtherPhotos is not null)
                foreach (var photo in vm.OtherPhotos)
                {
                    var stream = new StreamContent(photo.OpenReadStream());
                    stream.Headers.ContentType = new MediaTypeHeaderValue(photo.ContentType);
                    content.Add(stream, nameof(vm.OtherPhotos), photo.FileName);
                }

            var response = await _httpClient.PostAsync("products", content);
            await _handleErrorAsync(response);
        }

        public async Task UpdateAsync(EditProductVM vm)
        {
            var content = new MultipartFormDataContent
            {
                { new StringContent(vm.Id.ToString()), nameof(vm.Id)},
                { new StringContent(vm.Name), nameof(vm.Name)},
                { new StringContent(vm.Price.ToString()), nameof(vm.Price)},
                { new StringContent(vm.Description ?? ""), nameof(vm.Description)},
                { new StringContent(vm.Stock.ToString()), nameof(vm.Stock)},
                { new StringContent(vm.SKU), nameof(vm.SKU)},
                { new StringContent(vm.CategoryId.ToString()), nameof(vm.CategoryId)}
            };

            if (vm.SpeciesId.HasValue)
                content.Add(new StringContent(vm.SpeciesId.Value.ToString()), nameof(vm.SpeciesId));

            if (vm.MainPhoto is not null)
            {
                var mainStream = new StreamContent(vm.MainPhoto.OpenReadStream());
                mainStream.Headers.ContentType = new MediaTypeHeaderValue(vm.MainPhoto.ContentType);
                content.Add(mainStream, nameof(vm.MainPhoto), vm.MainPhoto.FileName);
            }

            if (vm.OtherPhotos is not null)
                foreach (var photo in vm.OtherPhotos)
                {
                    var stream = new StreamContent(photo.OpenReadStream());
                    stream.Headers.ContentType = new MediaTypeHeaderValue(photo.ContentType);
                    content.Add(stream, nameof(vm.OtherPhotos), photo.FileName);
                }

            var response = await _httpClient.PutAsync($"products/{vm.Id}", content);
            await _handleErrorAsync(response);
        }

        public async Task SoftDeleteAsync(long id)
        {
            var response = await _httpClient.DeleteAsync($"products/{id}/soft");
            await _handleErrorAsync(response);
        }

        public async Task RestoreAsync(long id)
        {
            var response = await _httpClient.PatchAsync($"products/{id}/restore", null);
            await _handleErrorAsync(response);
        }

        public async Task DeleteAsync(long id)
        {
            var response = await _httpClient.DeleteAsync($"products/{id}");
            await _handleErrorAsync(response);
        }
    }
}
