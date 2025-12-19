using Agency.ASP.Models.ActivityModel;
using System.ComponentModel.DataAnnotations;

namespace Agency.ASP.Models.Destination
{
    public class ModelDestinationDetails
    {
        public int Id { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public string Description { get; set; }
        public int ActivityCount { get; set; }
        public List<ModelActivityDetails> activities { get; set; }
        public string? ImageUrl { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime CreatedAt { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? UpdatedAt { get; set; }


    }
}
