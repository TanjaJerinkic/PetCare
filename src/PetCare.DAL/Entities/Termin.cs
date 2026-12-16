using System;

namespace PetCare.DAL.Entities
{
    public class Termin
    {
        public int TerminId { get; set; }
        public DateTime DatumVreme { get; set; }
        public string Status { get; set; } = "Zakazan";
        public string Napomena { get; set; } = string.Empty;
        public int LjubimacId { get; set; }
        public Ljubimac Ljubimac { get; set; } = null!;
        public int UslugaId { get; set; }
        public Usluga Usluga { get; set; } = null!;
        public int ZaposleniId { get; set; }
        public Zaposleni Zaposleni { get; set; } = null!;
    }
}