
namespace PetCare.Web.ViewModels
{
    public class PlacanjeViewModel
    {
        public int PlacanjeId { get; set; }
        public decimal Iznos { get; set; }
        public DateTime DatumPlacanja { get; set; }
        public string NacinPlacanja { get; set; } = string.Empty;
        public string Status { get; set; } = "Na čekanju";
        public int TerminId { get; set; }
        public string ImeLjubimca { get; set; } = string.Empty;
        public string NazivUsluge { get; set; } = string.Empty;
    }
}
