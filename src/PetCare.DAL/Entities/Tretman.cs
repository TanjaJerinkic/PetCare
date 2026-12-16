using System;

namespace PetCare.DAL.Entities
{
    public class Tretman
    {
        public int TretmanId { get; set; }
        public string Opis { get; set; } = string.Empty;
        public string Napomena { get; set; } = string.Empty;
        public DateTime DatumTretmana { get; set; }
        public int TerminId { get; set; }
        public Termin Termin { get; set; } = null!;
    }
}