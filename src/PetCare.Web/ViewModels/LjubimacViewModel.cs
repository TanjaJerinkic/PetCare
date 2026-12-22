
namespace PetCare.Web.ViewModels
{
    public class LjubimacViewModel
    {
        public int LjubimacId { get; set; }
        public string Ime { get; set; } = string.Empty;
        public string Vrsta { get; set; } = string.Empty;
        public string Rasa { get; set; } = string.Empty;
        public int Starost { get; set; }
        public string Pol { get; set; } = string.Empty;
        public string Napomena { get; set; } = string.Empty;
        public int KlijentId { get; set; }
        public string ImeKlijenta { get; set; } = string.Empty;
    }
}
