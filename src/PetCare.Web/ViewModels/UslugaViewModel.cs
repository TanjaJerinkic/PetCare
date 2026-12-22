
namespace PetCare.Web.ViewModels
{
    public class UslugaViewModel
    {
        public int UslugaId { get; set; }
        public string Naziv { get; set; } = string.Empty;
        public string Opis { get; set; } = string.Empty;
        public decimal Cena { get; set; }
        public int TrajanjeUMinutima { get; set; }
        public bool Aktivna { get; set; } = true;
    }
}
