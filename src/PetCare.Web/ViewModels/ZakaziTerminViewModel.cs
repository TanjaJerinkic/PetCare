
using System.ComponentModel.DataAnnotations;

namespace PetCare.Web.ViewModels
{
    public class ZakaziTerminViewModel
    {
        [Required(ErrorMessage = "Izaberite ljubimca.")]
        [Display(Name = "Ljubimac")]
        public int LjubimacId { get; set; }

        [Required(ErrorMessage = "Izaberite uslugu.")]
        [Display(Name = "Usluga")]
        public int UslugaId { get; set; }

        [Required(ErrorMessage = "Izaberite zaposlenog.")]
        [Display(Name = "Zaposleni")]
        public int ZaposleniId { get; set; }

        [Required(ErrorMessage = "Izaberite datum i vreme.")]
        [Display(Name = "Datum i vreme")]
        public DateTime DatumVreme { get; set; }

        [Display(Name = "Napomena")]
        public string Napomena { get; set; } = string.Empty;
    }
}
