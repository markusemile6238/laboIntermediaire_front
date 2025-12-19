using Agency.ASP.Models;
using Agency.ASP.Models.Destination;

namespace Agency.ASP.Services.Destination
{
    public class DestinationService : IDestinationService
    {
        private readonly IApiService _apiService;
        private readonly ILogger<DestinationService> _logger;
        private readonly string _endpoint = "Destination";

        public DestinationService(IApiService apiService, ILogger<DestinationService> logger)
        {
            _apiService = apiService;
            _logger = logger;
        }

        public async Task<ModelDestinationDetails> GetDestinationDetailsAsync(int id)
        {
            try
            {
                var apiResponse = await _apiService.GetByIdAsync<ApiResponse<ModelDestinationDetails>>(_endpoint, id);
                if (apiResponse is null)
                {
                    _logger.LogWarning("Réponse API est null");
                    return new ModelDestinationDetails();
                }
                if (apiResponse.Status != "Success" && apiResponse.Code != 200)
                {
                    _logger.LogWarning($"API retourne un Status non-success {apiResponse.Status}");
                    return new ModelDestinationDetails();
                }
                _logger.LogInformation($"Récupéré destinations détails ok !");
                return apiResponse.Data ?? new ModelDestinationDetails();
            }
            catch (HttpRequestException ex)
            {
                throw new HttpRequestException(ex.Message);
            }
            catch (Exception ex) {
                throw new Exception("Pas possible de récupéré les détails de la destination");
            }
            
        }

        public async Task<List<ModelDestinationList>> GetDestinationListAsync()
        {
            try
            {

                var apiResponse = await _apiService.GetAsync<ApiResponse<List<ModelDestinationList>>>(_endpoint);

                if (apiResponse == null)
                {
                    _logger.LogWarning("Réponse API est null");
                    return new List<ModelDestinationList>();
                }

                if (apiResponse.Status != "Success" && apiResponse.Code != 200)
                {
                    _logger.LogWarning($"API retourne un Status non-success {apiResponse.Status}");
                    return new List<ModelDestinationList>();
                }

                _logger.LogInformation($"Récupéré {apiResponse.Data?.Count ?? 0} destinations");
                return apiResponse.Data ?? new List<ModelDestinationList>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur dans GetDestinationListAsync: {ex.Message}");
                return new List<ModelDestinationList>();
            }



        }
    }
}
