using Agency.ASP.Models;
using Agency.ASP.Models.Destination;

namespace Agency.ASP.Services.Activities
{
    public interface IActivitiesService
    {
        Task<List<ModelDestinationList>> GetActivitiesListAsync();

        Task<ModelDestinationDetails> GetActivityDetailsAsync(int id);

        Task<ApiResponse> PostActivityAsynch(ModelActivityCreate destination);

    }
}
