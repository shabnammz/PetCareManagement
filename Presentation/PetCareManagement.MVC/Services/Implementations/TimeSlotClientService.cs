using PetCareManagement.MVC.Exceptions;
using PetCareManagement.MVC.Models;
using PetCareManagement.MVC.Services.Interfaces;
using PetCareManagement.MVC.ViewModels;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace PetCareManagement.MVC.Services.Implementations
{
    public class TimeSlotClientService : ITimeSlotClientService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _contextAccessor;

        public TimeSlotClientService(IHttpClientFactory factory, IHttpContextAccessor contextAccessor)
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

        public async Task CreateAsync(TimeSlotCreateVM vm)
        {
            var content = new MultipartFormDataContent
            {
                  { new StringContent(vm.StartTime.ToString("HH:mm:ss")), nameof(vm.StartTime) },
                  { new StringContent(vm.EndTime.ToString("HH:mm:ss")),   nameof(vm.EndTime)   }
            };
            var response = await _httpClient.PostAsync("timeslots", content);
            await _handleErrorAsync(response);
        }

        public async Task DeleteAsync(long id)
        {
            var response = await _httpClient.DeleteAsync($"timeslots/{id}");
            await _handleErrorAsync(response);
        }

        public async Task<List<TimeSlotListVM>> GetAllArchivedAsync(int page = 1, int take = 10)
        {
            var response = await _httpClient.GetAsync($"timeslots/archived?page={page}&take={take}");
            await _handleErrorAsync(response);
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<TimeSlotListVM>>(json, _jsonOptions())!;
        }

        public async Task<List<TimeSlotListVM>> GetAllAsync(int page = 1, int take = 10)
        {
            var response = await _httpClient.GetAsync($"timeslots?page={page}&take={take}");
            await _handleErrorAsync(response);
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<TimeSlotListVM>>(json, _jsonOptions())!;
        }

        public async Task<TimeSlotListVM> GetByIdAsync(long id)
        {
            var response = await _httpClient.GetAsync($"timeslots/{id}");
            await _handleErrorAsync(response);
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<TimeSlotListVM>(json, _jsonOptions())!;
        }

        public async Task RestoreAsync(long id)
        {
            var response = await _httpClient.PatchAsync($"timeslots/{id}/restore", null);
            await _handleErrorAsync(response);
        }

        public async Task SoftDeleteAsync(long id)
        {
            var response = await _httpClient.DeleteAsync($"timeslots/{id}/soft");
            await _handleErrorAsync(response);
        }

        public async Task UpdateAsync(TimeSlotEditVM vm)
        {
            var content = new MultipartFormDataContent
            {
                { new StringContent(vm.Id.ToString()),                   nameof(vm.Id)        },
                { new StringContent(vm.StartTime.ToString("HH:mm:ss")), nameof(vm.StartTime) },
                { new StringContent(vm.EndTime.ToString("HH:mm:ss")),   nameof(vm.EndTime)   }
            };
            var response = await _httpClient.PutAsync($"timeslots/{vm.Id}", content);
            await _handleErrorAsync(response);
        }

    }
}
