using Microsoft.EntityFrameworkCore;
using PetCare.BLL.DTOs;
using PetCare.BLL.Interfaces;
using PetCare.DAL.Data;
using PetCare.DAL.Entities;

namespace PetCare.BLL.Services
{
    public class ZaposleniService : IZaposleniService
    {
        private readonly PetCareDbContext _context;

        public ZaposleniService(PetCareDbContext context)
        {
            _context = context;
        }

        public async Task<List<ZaposleniDto>> GetAllAsync()
        {
            return await _context.Zaposleni
                .Select(z => new ZaposleniDto
                {
                    ZaposleniId = z.ZaposleniId,
                    Ime = z.Ime,
                    Prezime = z.Prezime,
                    Email = z.Email,
                    Telefon = z.Telefon,
                    Specijalnost = z.Specijalnost,
                    Aktivan = z.Aktivan,
                    ApplicationUserId = z.ApplicationUserId
                })
                .ToListAsync();
        }

        public async Task<ZaposleniDto?> GetByIdAsync(int id)
        {
            var zaposleni = await _context.Zaposleni.FindAsync(id);

            if (zaposleni == null)
                return null;

            return new ZaposleniDto
            {
                ZaposleniId = zaposleni.ZaposleniId,
                Ime = zaposleni.Ime,
                Prezime = zaposleni.Prezime,
                Email = zaposleni.Email,
                Telefon = zaposleni.Telefon,
                Specijalnost = zaposleni.Specijalnost,
                Aktivan = zaposleni.Aktivan,
                ApplicationUserId = zaposleni.ApplicationUserId
            };
        }

        public async Task<ZaposleniDto?> GetByApplicationUserIdAsync(string applicationUserId)
        {
            var zaposleni = await _context.Zaposleni
                .FirstOrDefaultAsync(z => z.ApplicationUserId == applicationUserId);

            if (zaposleni == null)
                return null;

            return new ZaposleniDto
            {
                ZaposleniId = zaposleni.ZaposleniId,
                Ime = zaposleni.Ime,
                Prezime = zaposleni.Prezime,
                Email = zaposleni.Email,
                Telefon = zaposleni.Telefon,
                Specijalnost = zaposleni.Specijalnost,
                Aktivan = zaposleni.Aktivan,
                ApplicationUserId = zaposleni.ApplicationUserId
            };
        }

        public async Task AddAsync(ZaposleniDto zaposleni)
        {
            var noviZaposleni = new Zaposleni
            {
                Ime = zaposleni.Ime,
                Prezime = zaposleni.Prezime,
                Email = zaposleni.Email,
                Telefon = zaposleni.Telefon,
                Specijalnost = zaposleni.Specijalnost,
                Aktivan = zaposleni.Aktivan,
                ApplicationUserId = zaposleni.ApplicationUserId
            };

            _context.Zaposleni.Add(noviZaposleni);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ZaposleniDto zaposleni)
        {
            var postojeciZaposleni = await _context.Zaposleni
                .FindAsync(zaposleni.ZaposleniId);

            if (postojeciZaposleni == null)
                return;

            postojeciZaposleni.Ime = zaposleni.Ime;
            postojeciZaposleni.Prezime = zaposleni.Prezime;
            postojeciZaposleni.Email = zaposleni.Email;
            postojeciZaposleni.Telefon = zaposleni.Telefon;
            postojeciZaposleni.Specijalnost = zaposleni.Specijalnost;
            postojeciZaposleni.Aktivan = zaposleni.Aktivan;

            if (zaposleni.ApplicationUserId != null)
                postojeciZaposleni.ApplicationUserId = zaposleni.ApplicationUserId;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var zaposleni = await _context.Zaposleni.FindAsync(id);

            if (zaposleni != null)
            {
                _context.Zaposleni.Remove(zaposleni);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<ZaposleniDto>> GetAktivniAsync()
        {
            return await _context.Zaposleni
                .Where(z => z.Aktivan)
                .Select(z => new ZaposleniDto
                {
                    ZaposleniId = z.ZaposleniId,
                    Ime = z.Ime,
                    Prezime = z.Prezime,
                    Email = z.Email,
                    Telefon = z.Telefon,
                    Specijalnost = z.Specijalnost,
                    Aktivan = z.Aktivan,
                    ApplicationUserId = z.ApplicationUserId
                })
                .ToListAsync();
        }
    }
}