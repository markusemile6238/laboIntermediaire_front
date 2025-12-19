
using Microsoft.AspNetCore.Http.HttpResults;
using System.Net.Http.Headers;

namespace Agency.ASP.Services
{
    public class ApiService : IApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ApiService> _logger;

        public ApiService(HttpClient httpClient, IConfiguration configuration, ILogger<ApiService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;

            //var baseUrl = _configuration["ApiSettings:BaseUrl"];
            //_httpClient.BaseAddress = new Uri(baseUrl);
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            // pour plus tard apiKey
            var apiKey = _configuration["ApiSettings:ApiKey"];
            if (!string.IsNullOrEmpty(apiKey))
            {
                _httpClient.DefaultRequestHeaders.Add("X-API-Key", apiKey);
            }

        }

        public Task<bool> DeleteAsync(string endpoint)
        {
            throw new NotImplementedException();
        }

        public async Task<T> GetAsync<T>(string endpoint)
        {

            var response = await _httpClient.GetAsync(endpoint);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<T>();

        }



        public async Task<T> GetByIdAsync<T>(string endpoint, int id)
        {          

                var response = await _httpClient.GetAsync($"{endpoint}/{id}");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<T>();         
            
        }

        public async Task<TResponse> PostAsync<TRequest, TResponse>(string endpoint, TRequest data)
        {
            var response = await _httpClient.PostAsJsonAsync(endpoint, data);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<TResponse>();
        }

        public Task<T> PutAsync<T>(string endpoint, T data)
        {
            throw new NotImplementedException();
        }
    }
}
