
namespace PetCare.BLL.DTOs
{
    public class KlijentDto
    {
        public int KlijentId { get; set; }
        public string Ime { get; set; } = string.Empty;
        public string Prezime { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string Adresa { get; set; } = string.Empty;
    }
}
