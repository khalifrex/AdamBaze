using EventBookingSystem.Web.Models;
using System.Text;
using System.Text.Json;

namespace EventBookingSystem.Web.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;

        public ApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        // Event API methods
        public async Task<List<EventViewModel>> GetAllEventsAsync()
        {
            var response = await _httpClient.GetAsync("api/Event/Get");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<EventViewModel>>(json, _jsonOptions) ?? new List<EventViewModel>();
            }
            return new List<EventViewModel>();
        }

        public async Task<EventViewModel?> GetEventByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/Event/Get/{id}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<EventViewModel>(json, _jsonOptions);
            }
            return null;
        }

        public async Task<List<EventViewModel>> GetEventsByTypeAsync(int eventTypeId)
        {
            var response = await _httpClient.GetAsync($"api/Event/GetByEventType/{eventTypeId}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<EventViewModel>>(json, _jsonOptions) ?? new List<EventViewModel>();
            }
            return new List<EventViewModel>();
        }

        public async Task<List<EventViewModel>> SearchEventsAsync(string searchTerm)
        {
            var response = await _httpClient.GetAsync($"api/Event/Search?searchTerm={Uri.EscapeDataString(searchTerm)}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<EventViewModel>>(json, _jsonOptions) ?? new List<EventViewModel>();
            }
            return new List<EventViewModel>();
        }

        public async Task<bool> CreateEventAsync(EventViewModel eventModel)
        {
            var json = JsonSerializer.Serialize(eventModel, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync("api/Event/Post", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateEventAsync(EventViewModel eventModel)
        {
            var json = JsonSerializer.Serialize(eventModel, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PutAsync("api/Event/Put", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateEventCapacityAsync(int id, int capacity)
        {
            var response = await _httpClient.PutAsync($"api/Event/UpdateCapacity/{id}/{capacity}", null);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteEventAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Event/Delete/{id}");
            return response.IsSuccessStatusCode;
        }

        // EventType API methods
        public async Task<List<EventTypeViewModel>> GetAllEventTypesAsync()
        {
            var response = await _httpClient.GetAsync("api/EventType/Get");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<EventTypeViewModel>>(json, _jsonOptions) ?? new List<EventTypeViewModel>();
            }
            return new List<EventTypeViewModel>();
        }

        public async Task<EventTypeViewModel?> GetEventTypeByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/EventType/Get/{id}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<EventTypeViewModel>(json, _jsonOptions);
            }
            return null;
        }

        public async Task<bool> CreateEventTypeAsync(EventTypeViewModel eventTypeModel)
        {
            var json = JsonSerializer.Serialize(eventTypeModel, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync("api/EventType/Post", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateEventTypeAsync(EventTypeViewModel eventTypeModel)
        {
            var json = JsonSerializer.Serialize(eventTypeModel, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PutAsync("api/EventType/Put", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteEventTypeAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/EventType/Delete/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}