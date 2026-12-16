namespace PetCare.DAL.Entities
{
    public class Ljubimac
    {
        public int LjubimacId { get; set; }
        public string Ime { get; set; } = string.Empty;
        public string Vrsta { get; set; } = string.Empty;
        public string Rasa { get; set; } = string.Empty;
        public int Starost { get; set; }
        public string Pol { get; set; } = string.Empty;
        public string Napomena { get; set; } = string.Empty;
        public int KlijentId { get; set; }
        public Klijent Klijent { get; set; } = null!;
    }
}