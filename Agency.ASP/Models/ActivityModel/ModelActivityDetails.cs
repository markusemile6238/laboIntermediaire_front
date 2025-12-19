namespace Agency.ASP.Models.ActivityModel
{
    public class ModelActivityDetails
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public double Price { get; private set; }
        public int DestinationId { get; private set; }
        public string? ImageUrl { get; private set; }
    }
}
