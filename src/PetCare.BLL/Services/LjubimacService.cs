using Microsoft.EntityFrameworkCore;
using PetCare.BLL.DTOs;
using PetCare.BLL.Interfaces;
using PetCare.DAL.Data;
using PetCare.DAL.Entities;

namespace PetCare.BLL.Services
{
    public class LjubimacService : ILjubimacService
    {
        private readonly PetCareDbContext _context;

        public LjubimacService(PetCareDbContext context)
        {
            _context = context;
        }

        public async Task<List<LjubimacDto>> GetAllAsync()
        {
            return await _context.Ljubimci
                .Include(l => l.Klijent)
                .Select(l => new LjubimacDto
                {
                    LjubimacId = l.LjubimacId,
                    Ime = l.Ime,
                    Vrsta = l.Vrsta,
                    Rasa = l.Rasa,
                    Starost = l.Starost,
                    Pol = l.Pol,
                    Napomena = l.Napomena,
                    KlijentId = l.KlijentId,
                    ImeKlijenta = l.Klijent != null
                        ? l.Klijent.Ime + " " + l.Klijent.Prezime
                        : ""
                })
                .ToListAsync();
        }

        public async Task<LjubimacDto?> GetByIdAsync(int id)
        {
            return await _context.Ljubimci
                .Where(l => l.LjubimacId == id)
                .Select(l => new LjubimacDto
                {
                    LjubimacId = l.LjubimacId,
                    Ime = l.Ime,
                    Vrsta = l.Vrsta,
                    Rasa = l.Rasa,
                    Starost = l.Starost,
                    Pol = l.Pol,
                    Napomena = l.Napomena,
                    KlijentId = l.KlijentId,
                    ImeKlijenta = l.Klijent != null
                        ? l.Klijent.Ime + " " + l.Klijent.Prezime
                        : ""
                })
                .FirstOrDefaultAsync();
        }

        public async Task AddAsync(LjubimacDto dto)
        {
            var ljubimac = new Ljubimac
            {
                Ime = dto.Ime,
                Vrsta = dto.Vrsta,
                Rasa = dto.Rasa,
                Starost = dto.Starost,
                Pol = dto.Pol,
                Napomena = dto.Napomena,
                KlijentId = dto.KlijentId
            };

            _context.Ljubimci.Add(ljubimac);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(LjubimacDto dto)
        {
            var ljubimac = await _context.Ljubimci
                .FirstOrDefaultAsync(l => l.LjubimacId == dto.LjubimacId);

            if (ljubimac == null)
                return;

            ljubimac.Ime = dto.Ime;
            ljubimac.Vrsta = dto.Vrsta;
            ljubimac.Rasa = dto.Rasa;
            ljubimac.Starost = dto.Starost;
            ljubimac.Pol = dto.Pol;
            ljubimac.Napomena = dto.Napomena;
            ljubimac.KlijentId = dto.KlijentId;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var ljubimac = await _context.Ljubimci.FindAsync(id);

            if (ljubimac != null)
            {
                _context.Ljubimci.Remove(ljubimac);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<LjubimacDto>> GetByKlijentIdAsync(int klijentId)
        {
            return await _context.Ljubimci
                .Where(l => l.KlijentId == klijentId)
                .Select(l => new LjubimacDto
                {
                    LjubimacId = l.LjubimacId,
                    Ime = l.Ime,
                    Vrsta = l.Vrsta,
                    Rasa = l.Rasa,
                    Starost = l.Starost,
                    Pol = l.Pol,
                    Napomena = l.Napomena,
                    KlijentId = l.KlijentId
                })
                .ToListAsync();
        }

        public async Task AddForKlijentAsync(LjubimacDto dto, int klijentId)
        {
            var ljubimac = new Ljubimac
            {
                Ime = dto.Ime,
                Vrsta = dto.Vrsta,
                Rasa = dto.Rasa,
                Starost = dto.Starost,
                Pol = dto.Pol,
                Napomena = dto.Napomena,
                KlijentId = klijentId
            };

            _context.Ljubimci.Add(ljubimac);
            await _context.SaveChangesAsync();
        }
    }
}