using Microsoft.EntityFrameworkCore;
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

        public async Task<List<Placanje>> GetAllAsync()
        {
            return await _context.Placanja
                .Include(p => p.Termin)
                    .ThenInclude(t => t.Ljubimac)
                .Include(p => p.Termin)
                    .ThenInclude(t => t.Usluga)
                .ToListAsync();
        }

        public async Task<Placanje?> GetByIdAsync(int id)
        {
            return await _context.Placanja
                .Include(p => p.Termin)
                    .ThenInclude(t => t.Ljubimac)
                .Include(p => p.Termin)
                    .ThenInclude(t => t.Usluga)
                .FirstOrDefaultAsync(p => p.PlacanjeId == id);
        }

        public async Task AddAsync(Placanje placanje)
        {
            _context.Placanja.Add(placanje);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Placanje placanje)
        {
            _context.Placanja.Update(placanje);
            await _context.SaveChangesAsync();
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