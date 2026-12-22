namespace PetCare.Web.ViewModels
{
    public class TerminViewModel
    {
        public int TerminId { get; set; }
        public DateTime DatumVreme { get; set; }
        public string Status { get; set; } = "Zakazan";
        public string Napomena { get; set; } = string.Empty;
        public int LjubimacId { get; set; }
        public string ImeLjubimca { get; set; } = string.Empty;
        public string ImeVlasnika { get; set; } = string.Empty;
        public string PrezimeVlasnika { get; set; } = string.Empty;
        public int UslugaId { get; set; }
        public string NazivUsluge { get; set; } = string.Empty;
        public int ZaposleniId { get; set; }
        public string ImeZaposlenog { get; set; } = string.Empty;
        public string PrezimeZaposlenog { get; set; } = string.Empty;
    }
}