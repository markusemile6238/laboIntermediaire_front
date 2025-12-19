using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Agency.ASP.Models.Destination
{
    public class ModelDestinationList
    {
        public int Id { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public string Description { get; set; }
        public int ActivityCount { get; set; }
        public string? ImageUrl { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime CreatedAt { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? UpdatedAt { get; set; }




    }
}
