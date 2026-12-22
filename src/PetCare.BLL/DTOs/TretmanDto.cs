namespace PetCare.BLL.DTOs
{
    public class TretmanDto
    {
        public int TretmanId { get; set; }
        public string Opis { get; set; } = string.Empty;
        public string Napomena { get; set; } = string.Empty;
        public DateTime DatumTretmana { get; set; }
        public int TerminId { get; set; }
        public string ImeLjubimca { get; set; } = string.Empty;
        public string NazivUsluge { get; set; } = string.Empty;
    }
}