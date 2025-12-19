namespace Agency.ASP.Models.Destination
{
    public class ModelDestinationListWithAdd
    {
        public IEnumerable<ModelDestinationList> Destinations { get; set; }
        public ModelDestinationCreate NewDestination { get; set; }
    }
}
