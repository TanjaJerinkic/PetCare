
using Microsoft.EntityFrameworkCore;
using PetCare.BLL.DTOs;
using PetCare.BLL.Interfaces;
using PetCare.DAL.Data;
using PetCare.DAL.Entities;

namespace PetCare.BLL.Services
{
    public class PlacanjeService : IPlacanjeService
    {
        private readonly PetCareDbContext _context;

        public PlacanjeService(PetCareDbContext context)
        {
            _context = context;
        }

        public async Task<List<PlacanjeDto>> GetAllAsync()
        {
            return await _context.Placanja
                .Select(p => new PlacanjeDto
                {
                    PlacanjeId = p.PlacanjeId,
                    Iznos = p.Iznos,
                    DatumPlacanja = p.DatumPlacanja,
                    NacinPlacanja = p.NacinPlacanja,
                    Status = p.Status,
                    TerminId = p.TerminId,
                    ImeLjubimca = p.Termin != null && p.Termin.Ljubimac != null
                        ? p.Termin.Ljubimac.Ime : string.Empty,
                    NazivUsluge = p.Termin != null && p.Termin.Usluga != null
                        ? p.Termin.Usluga.Naziv : string.Empty
                })
                .ToListAsync();
        }

        public async Task<PlacanjeDto?> GetByIdAsync(int id)
        {
            return await _context.Placanja
                .Where(p => p.PlacanjeId == id)
                .Select(p => new PlacanjeDto
                {
                    PlacanjeId = p.PlacanjeId,
                    Iznos = p.Iznos,
                    DatumPlacanja = p.DatumPlacanja,
                    NacinPlacanja = p.NacinPlacanja,
                    Status = p.Status,
                    TerminId = p.TerminId,
                    ImeLjubimca = p.Termin != null && p.Termin.Ljubimac != null
                        ? p.Termin.Ljubimac.Ime : string.Empty,
                    NazivUsluge = p.Termin != null && p.Termin.Usluga != null
                        ? p.Termin.Usluga.Naziv : string.Empty
                })
                .FirstOrDefaultAsync();
        }

        public async Task AddAsync(PlacanjeDto placanje)
        {
            var novoPlacanje = new Placanje
            {
                Iznos = placanje.Iznos,
                DatumPlacanja = placanje.DatumPlacanja,
                NacinPlacanja = placanje.NacinPlacanja,
                Status = placanje.Status,
                TerminId = placanje.TerminId
            };

            _context.Placanja.Add(novoPlacanje);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(PlacanjeDto placanje)
        {
            var postojecePlacanje = await _context.Placanja
                .FindAsync(placanje.PlacanjeId);

            if (postojecePlacanje != null)
            {
                postojecePlacanje.Iznos = placanje.Iznos;
                postojecePlacanje.DatumPlacanja = placanje.DatumPlacanja;
                postojecePlacanje.NacinPlacanja = placanje.NacinPlacanja;
                postojecePlacanje.Status = placanje.Status;
                postojecePlacanje.TerminId = placanje.TerminId;

                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var placanje = await _context.Placanja.FindAsync(id);

            if (placanje != null)
            {
                _context.Placanja.Remove(placanje);
                await _context.SaveChangesAsync();
            }
        }
    }
}
