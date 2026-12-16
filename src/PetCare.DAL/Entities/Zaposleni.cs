
namespace PetCare.DAL.Entities
{
    public class Zaposleni
    {
        public int ZaposleniId { get; set; }
        public string Ime { get; set; } = string.Empty;
        public string Prezime { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string Specijalnost { get; set; } = string.Empty;
        public bool Aktivan { get; set; } = true;
        public string? ApplicationUserId { get; set; }
        public ApplicationUser? ApplicationUser { get; set; }
    }
}
