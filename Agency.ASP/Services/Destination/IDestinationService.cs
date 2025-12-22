using Agency.ASP.Models;
using Agency.ASP.Models.ActivityModel;
using Agency.ASP.Models.Destination;

namespace Agency.ASP.Services.Destination
{
    public interface IDestinationService
    {
        Task<List<ModelDestinationList>> GetDestinationListAsync();

        Task<ModelDestinationDetails> GetDestinationDetailsAsync(int id);

        Task<ApiResponse> PostDestinationAsynch(ModelDestinationCreate destination);

    }
}
