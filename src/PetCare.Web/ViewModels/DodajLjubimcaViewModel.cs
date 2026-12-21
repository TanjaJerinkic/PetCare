
using System.ComponentModel.DataAnnotations;

namespace PetCare.Web.ViewModels
{
    public class DodajLjubimcaViewModel
    {
        [Required(ErrorMessage = "Unesite ime ljubimca.")]
        [Display(Name = "Ime ljubimca")]
        public string Ime { get; set; } = string.Empty;

        [Required(ErrorMessage = "Unesite vrstu ljubimca.")]
        [Display(Name = "Vrsta")]
        public string Vrsta { get; set; } = string.Empty;

        [Required(ErrorMessage = "Unesite rasu ljubimca.")]
        [Display(Name = "Rasa")]
        public string Rasa { get; set; } = string.Empty;

        [Range(0, 100, ErrorMessage = "Starost mora biti između 0 i 100.")]
        [Display(Name = "Starost")]
        public int Starost { get; set; }

        [Required(ErrorMessage = "Izaberite pol ljubimca.")]
        [Display(Name = "Pol")]
        public string Pol { get; set; } = string.Empty;

        [Display(Name = "Napomena")]
        public string Napomena { get; set; } = string.Empty;
    }
}
