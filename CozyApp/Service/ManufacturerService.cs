using CozyComfortApp.Models;
using System.Net.Http.Json;

namespace CozyComfortApp.Services
{
    public class ManufacturerService
    {
        private readonly HttpClient _httpClient;

        public ManufacturerService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        
        public async Task<bool> SendBulkOrderAsync(FactoryRequest order)
        {
            try
            {
                
                var response = await _httpClient.PostAsJsonAsync("api/manufacturer/bulk-order", order);
                return response.IsSuccessStatusCode;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}