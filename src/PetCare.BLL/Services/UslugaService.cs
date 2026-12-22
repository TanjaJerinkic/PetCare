
using Microsoft.EntityFrameworkCore;
using PetCare.BLL.DTOs;
using PetCare.BLL.Interfaces;
using PetCare.DAL.Data;
using PetCare.DAL.Entities;

namespace PetCare.BLL.Services
{
    public class UslugaService : IUslugaService
    {
        private readonly PetCareDbContext _context;

        public UslugaService(PetCareDbContext context)
        {
            _context = context;
        }

        public async Task<List<UslugaDto>> GetAllAsync()
        {
            return await _context.Usluge
                .Select(u => new UslugaDto
                {
                    UslugaId = u.UslugaId,
                    Naziv = u.Naziv,
                    Opis = u.Opis,
                    Cena = u.Cena,
                    TrajanjeUMinutima = u.TrajanjeUMinutima,
                    Aktivna = u.Aktivna
                })
                .ToListAsync();
        }

        public async Task<UslugaDto?> GetByIdAsync(int id)
        {
            return await _context.Usluge
                .Where(u => u.UslugaId == id)
                .Select(u => new UslugaDto
                {
                    UslugaId = u.UslugaId,
                    Naziv = u.Naziv,
                    Opis = u.Opis,
                    Cena = u.Cena,
                    TrajanjeUMinutima = u.TrajanjeUMinutima,
                    Aktivna = u.Aktivna
                })
                .FirstOrDefaultAsync();
        }

        public async Task AddAsync(UslugaDto dto)
        {
            var usluga = new Usluga
            {
                Naziv = dto.Naziv,
                Opis = dto.Opis,
                Cena = dto.Cena,
                TrajanjeUMinutima = dto.TrajanjeUMinutima,
                Aktivna = dto.Aktivna
            };

            _context.Usluge.Add(usluga);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(UslugaDto dto)
        {
            var usluga = await _context.Usluge
                .FirstOrDefaultAsync(u => u.UslugaId == dto.UslugaId);

            if (usluga == null)
                return;

            usluga.Naziv = dto.Naziv;
            usluga.Opis = dto.Opis;
            usluga.Cena = dto.Cena;
            usluga.TrajanjeUMinutima = dto.TrajanjeUMinutima;
            usluga.Aktivna = dto.Aktivna;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var usluga = await _context.Usluge.FindAsync(id);

            if (usluga != null)
            {
                _context.Usluge.Remove(usluga);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<UslugaDto>> GetAktivneAsync()
        {
            return await _context.Usluge
                .Where(u => u.Aktivna)
                .Select(u => new UslugaDto
                {
                    UslugaId = u.UslugaId,
                    Naziv = u.Naziv,
                    Opis = u.Opis,
                    Cena = u.Cena,
                    TrajanjeUMinutima = u.TrajanjeUMinutima,
                    Aktivna = u.Aktivna
                })
                .ToListAsync();
        }
    }
}
