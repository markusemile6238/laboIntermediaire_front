using Agency.ASP.Models;
using Agency.ASP.Models.ActivityModel;
using Agency.ASP.Models.Destination;
using static System.Runtime.InteropServices.JavaScript.JSType;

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

            #region GET DESTINATION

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
                catch (Exception ex)
                {
                    throw new Exception("Pas possible de récupéré les détails de la destination");
                }

            }

            #endregion

            #region GET DESTINATION BY ID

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



            #endregion


            public async Task<ApiResponse> PostDestinationAsynch(ModelDestinationCreate destination)
            {
                    if(destination == null) throw new ArgumentNullException(nameof(destination));

                    var json = System.Text.Json.JsonSerializer.Serialize(destination);
                    _logger.LogDebug($"Envoi JSON: {json}");

            try
                {
                     var apiResponse = await _apiService.PostAsync<ModelDestinationCreate,ApiResponse>(_endpoint,destination);

                    if (apiResponse == null)
                    {
                        _logger.LogWarning("Réponse API est null");
                    }

                    if (apiResponse?.Status != "Success" && apiResponse?.Code != 200)
                    {
                        _logger.LogWarning($"API retourne un Status non-success {apiResponse.Status}");
                    }

                    _logger.LogInformation($"Création de la destination réussit !");
                    return apiResponse;

                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }

        }
    }
