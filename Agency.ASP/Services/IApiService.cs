namespace Agency.ASP.Services
{
    public interface IApiService
    {
        Task<T> GetAsync<T>(string endpoint);
        Task<TResponse> PostAsync<TRequest, TResponse>(string endpoint, TRequest data);
        Task<T> PutAsync<T>(string endpoint, T data);
        Task<bool> DeleteAsync(string endpoint);
    }
}
