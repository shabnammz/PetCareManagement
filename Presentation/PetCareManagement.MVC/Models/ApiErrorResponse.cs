using System.Text.Json.Serialization;

namespace PetCareManagement.MVC.Models
{
    public class ApiErrorResponse
    {
        [JsonPropertyName("error")]
        public string? Error { get; set; }
    }
}
