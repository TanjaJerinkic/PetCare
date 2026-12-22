
using Microsoft.EntityFrameworkCore;
using PetCare.BLL.DTOs;
using PetCare.BLL.Interfaces;
using PetCare.DAL.Data;
using PetCare.DAL.Entities;

namespace PetCare.BLL.Services
{
    public class KlijentService : IKlijentService
    {
        private readonly PetCareDbContext _context;

        public KlijentService(PetCareDbContext context)
        {
            _context = context;
        }

        public async Task<List<KlijentDto>> GetAllAsync()
        {
            return await _context.Klijenti
                .Select(k => new KlijentDto
                {
                    KlijentId = k.KlijentId,
                    Ime = k.Ime,
                    Prezime = k.Prezime,
                    Email = k.Email,
                    Telefon = k.Telefon,
                    Adresa = k.Adresa
                })
                .ToListAsync();
        }

        public async Task<KlijentDto?> GetByIdAsync(int id)
        {
            var klijent = await _context.Klijenti
                .FirstOrDefaultAsync(k => k.KlijentId == id);

            if (klijent == null)
                return null;

            return new KlijentDto
            {
                KlijentId = klijent.KlijentId,
                Ime = klijent.Ime,
                Prezime = klijent.Prezime,
                Email = klijent.Email,
                Telefon = klijent.Telefon,
                Adresa = klijent.Adresa
            };
        }

        public async Task AddAsync(KlijentDto dto)
        {
            var klijent = new Klijent
            {
                Ime = dto.Ime,
                Prezime = dto.Prezime,
                Email = dto.Email,
                Telefon = dto.Telefon,
                Adresa = dto.Adresa
            };

            _context.Klijenti.Add(klijent);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(KlijentDto dto)
        {
            var klijent = await _context.Klijenti
                .FirstOrDefaultAsync(k => k.KlijentId == dto.KlijentId);

            if (klijent == null)
                return;

            klijent.Ime = dto.Ime;
            klijent.Prezime = dto.Prezime;
            klijent.Email = dto.Email;
            klijent.Telefon = dto.Telefon;
            klijent.Adresa = dto.Adresa;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var klijent = await _context.Klijenti.FindAsync(id);

            if (klijent != null)
            {
                _context.Klijenti.Remove(klijent);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<KlijentDto?> GetByApplicationUserIdAsync(string applicationUserId)
        {
            var klijent = await _context.Klijenti
                .FirstOrDefaultAsync(k => k.ApplicationUserId == applicationUserId);

            if (klijent == null)
                return null;

            return new KlijentDto
            {
                KlijentId = klijent.KlijentId,
                Ime = klijent.Ime,
                Prezime = klijent.Prezime,
                Email = klijent.Email,
                Telefon = klijent.Telefon,
                Adresa = klijent.Adresa
            };
        }
    }
}
