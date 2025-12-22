using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Agency.ASP.Models.ActivityModel
{
    public class ModelDestinationCreate
    {

        [Display(Name="name")]
        [Required(ErrorMessage ="Le nom del'activité est requis.")]
        [MaxLength(150,ErrorMessage ="Le nom du pays ne peut etre composé de plus de 80 caractères")]
        public string Name { get; set; }

        [Display(Name="description")]
        [Required(ErrorMessage ="La description est requise est requise.")]
        public string Description { get; set; }

        [Display(Name="price")]
        [Required(ErrorMessage ="Le prix est requise.")]
        public string Price { get; set; }

        [Required(ErrorMessage ="La destination est requis.")]
        public List<ModelDest> { get; set; }

        [DataType(DataType.ImageUrl)]
        public string? ImageUrl { get; set; }


    }
}
