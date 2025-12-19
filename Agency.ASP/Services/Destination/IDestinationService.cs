using Agency.ASP.Models.Destination;

namespace Agency.ASP.Services.Destination
{
    public interface IDestinationService
    {
        Task<List<ModelDestinationList>> GetDestinationListAsync();

        Task<ModelDestinationDetails> GetDestinationDetailsAsync(int id);
    }
}
