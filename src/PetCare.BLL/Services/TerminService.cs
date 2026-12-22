
using Microsoft.EntityFrameworkCore;
using PetCare.BLL.DTOs;
using PetCare.BLL.Interfaces;
using PetCare.DAL.Data;
using PetCare.DAL.Entities;

namespace PetCare.BLL.Services
{
    public class TerminService : ITerminService
    {
        private readonly PetCareDbContext _context;

        public TerminService(PetCareDbContext context)
        {
            _context = context;
        }

        public async Task<List<TerminDto>> GetAllAsync()
        {
            return await _context.Termini
                .Select(t => new TerminDto
                {
                    TerminId = t.TerminId,
                    DatumVreme = t.DatumVreme,
                    Status = t.Status,
                    Napomena = t.Napomena,

                    LjubimacId = t.LjubimacId,
                    ImeLjubimca = t.Ljubimac != null
                        ? t.Ljubimac.Ime : string.Empty,
                    ImeVlasnika = t.Ljubimac != null && t.Ljubimac.Klijent != null
                        ? t.Ljubimac.Klijent.Ime : string.Empty,
                    PrezimeVlasnika = t.Ljubimac != null && t.Ljubimac.Klijent != null
                        ? t.Ljubimac.Klijent.Prezime : string.Empty,

                    UslugaId = t.UslugaId,
                    NazivUsluge = t.Usluga != null
                        ? t.Usluga.Naziv : string.Empty,

                    ZaposleniId = t.ZaposleniId,
                    ImeZaposlenog = t.Zaposleni != null
                        ? t.Zaposleni.Ime : string.Empty,
                    PrezimeZaposlenog = t.Zaposleni != null
                        ? t.Zaposleni.Prezime : string.Empty
                })
                .ToListAsync();
        }

        public async Task<TerminDto?> GetByIdAsync(int id)
        {
            return await _context.Termini
                .Where(t => t.TerminId == id)
                .Select(t => new TerminDto
                {
                    TerminId = t.TerminId,
                    DatumVreme = t.DatumVreme,
                    Status = t.Status,
                    Napomena = t.Napomena,

                    LjubimacId = t.LjubimacId,
                    ImeLjubimca = t.Ljubimac != null
                        ? t.Ljubimac.Ime : string.Empty,
                    ImeVlasnika = t.Ljubimac != null && t.Ljubimac.Klijent != null
                        ? t.Ljubimac.Klijent.Ime : string.Empty,
                    PrezimeVlasnika = t.Ljubimac != null && t.Ljubimac.Klijent != null
                        ? t.Ljubimac.Klijent.Prezime : string.Empty,

                    UslugaId = t.UslugaId,
                    NazivUsluge = t.Usluga != null
                        ? t.Usluga.Naziv : string.Empty,

                    ZaposleniId = t.ZaposleniId,
                    ImeZaposlenog = t.Zaposleni != null
                        ? t.Zaposleni.Ime : string.Empty,
                    PrezimeZaposlenog = t.Zaposleni != null
                        ? t.Zaposleni.Prezime : string.Empty
                })
                .FirstOrDefaultAsync();
        }

        public async Task AddAsync(TerminDto termin)
        {
            var noviTermin = new Termin
            {
                DatumVreme = termin.DatumVreme,
                Status = termin.Status,
                Napomena = termin.Napomena,
                LjubimacId = termin.LjubimacId,
                UslugaId = termin.UslugaId,
                ZaposleniId = termin.ZaposleniId
            };

            _context.Termini.Add(noviTermin);
            await _context.SaveChangesAsync();
        }

        public async Task<string?> ZakaziZaKlijentaAsync(
            TerminDto termin, int klijentId)
        {
            if (termin.DatumVreme <= DateTime.Now)
                return "Termin mora biti zakazan za budući datum i vreme.";

            var ljubimac = await _context.Ljubimci
                .FirstOrDefaultAsync(l =>
                    l.LjubimacId == termin.LjubimacId &&
                    l.KlijentId == klijentId);

            if (ljubimac == null)
                return "Izabrani ljubimac ne pripada ovom klijentu.";

            var usluga = await _context.Usluge
                .FirstOrDefaultAsync(u =>
                    u.UslugaId == termin.UslugaId &&
                    u.Aktivna);

            if (usluga == null)
                return "Izabrana usluga nije dostupna.";

            var zaposleni = await _context.Zaposleni
                .FirstOrDefaultAsync(z =>
                    z.ZaposleniId == termin.ZaposleniId &&
                    z.Aktivan);

            if (zaposleni == null)
                return "Izabrani zaposleni nije dostupan.";

            termin.Status = "Zakazan";

            await AddAsync(termin);

            return null;
        }

        public async Task UpdateAsync(TerminDto termin)
        {
            var postojeciTermin = await _context.Termini
                .FindAsync(termin.TerminId);

            if (postojeciTermin == null)
                return;

            postojeciTermin.DatumVreme = termin.DatumVreme;
            postojeciTermin.Status = termin.Status;
            postojeciTermin.Napomena = termin.Napomena;
            postojeciTermin.LjubimacId = termin.LjubimacId;
            postojeciTermin.UslugaId = termin.UslugaId;
            postojeciTermin.ZaposleniId = termin.ZaposleniId;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var termin = await _context.Termini.FindAsync(id);

            if (termin != null)
            {
                _context.Termini.Remove(termin);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<TerminDto>> GetByKlijentIdAsync(int klijentId)
        {
            return await _context.Termini
                .Where(t => t.Ljubimac != null &&
                            t.Ljubimac.KlijentId == klijentId)
                .OrderByDescending(t => t.DatumVreme)
                .Select(t => new TerminDto
                {
                    TerminId = t.TerminId,
                    DatumVreme = t.DatumVreme,
                    Status = t.Status,
                    Napomena = t.Napomena,

                    LjubimacId = t.LjubimacId,
                    ImeLjubimca = t.Ljubimac != null
                        ? t.Ljubimac.Ime : string.Empty,

                    UslugaId = t.UslugaId,
                    NazivUsluge = t.Usluga != null
                        ? t.Usluga.Naziv : string.Empty,

                    ZaposleniId = t.ZaposleniId,
                    ImeZaposlenog = t.Zaposleni != null
                        ? t.Zaposleni.Ime : string.Empty,
                    PrezimeZaposlenog = t.Zaposleni != null
                        ? t.Zaposleni.Prezime : string.Empty
                })
                .ToListAsync();
        }

        public async Task<List<TerminDto>> GetByZaposleniIdAsync(int zaposleniId)
        {
            return await _context.Termini
                .Where(t => t.ZaposleniId == zaposleniId)
                .OrderBy(t => t.DatumVreme)
                .Select(t => new TerminDto
                {
                    TerminId = t.TerminId,
                    DatumVreme = t.DatumVreme,
                    Status = t.Status,
                    Napomena = t.Napomena,

                    LjubimacId = t.LjubimacId,
                    ImeLjubimca = t.Ljubimac != null
                        ? t.Ljubimac.Ime : string.Empty,

                    UslugaId = t.UslugaId,
                    NazivUsluge = t.Usluga != null
                        ? t.Usluga.Naziv : string.Empty,

                    ZaposleniId = t.ZaposleniId
                })
                .ToListAsync();
        }
    }
}
