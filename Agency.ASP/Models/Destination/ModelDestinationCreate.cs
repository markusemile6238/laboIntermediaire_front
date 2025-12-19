using System.ComponentModel.DataAnnotations;

namespace Agency.ASP.Models.Destination
{
    public class ModelDestinationCreate
    {
        [Required(ErrorMessage ="Le nom du pays est requis.")]
        [MaxLength(80,ErrorMessage ="Le nom du pays ne peut etre composé de plus de 80 caractères")]
        public string Country { get; set; }

        [Required(ErrorMessage ="Le nom de la ville est requise.")]
        [MaxLength(80,ErrorMessage ="Le de la ville ne peut etre composé de plus de 80 caractères")]
        public string City { get; set; }

        [Required(ErrorMessage ="La description est requise.")]
        public string Description { get; set; }

        [DataType(DataType.ImageUrl)]
        public string? ImageUrl { get; set; }
    }
}
