using System.ComponentModel.DataAnnotations;

namespace PetCare.Web.ViewModels
{
    public class KreiranjeNalogaZaposlenogViewModel
    {
        public int ZaposleniId { get; set; }

        [Required(ErrorMessage = "Unesite lozinku.")]
        [StringLength(100, MinimumLength = 6,
            ErrorMessage = "Lozinka mora imati najmanje 6 karaktera.")]
        [DataType(DataType.Password)]
        public string Lozinka { get; set; } = string.Empty;

        [Required(ErrorMessage = "Potvrdite lozinku.")]
        [Compare("Lozinka", ErrorMessage = "Lozinke se ne podudaraju.")]
        [DataType(DataType.Password)]
        public string PotvrdaLozinke { get; set; } = string.Empty;
    }
}