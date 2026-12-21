
using Microsoft.EntityFrameworkCore;
using PetCare.BLL.Interfaces;
using PetCare.DAL.Data;
using PetCare.DAL.Entities;

namespace PetCare.BLL.Services
{
    public class TretmanService : ITretmanService
    {
        private readonly PetCareDbContext _context;

        public TretmanService(PetCareDbContext context)
        {
            _context = context;
        }

        public async Task<List<Tretman>> GetAllAsync()
        {
            return await _context.Tretmani
                .Include(t => t.Termin)
                    .ThenInclude(t => t.Ljubimac)
                .Include(t => t.Termin)
                    .ThenInclude(t => t.Usluga)
                .OrderByDescending(t => t.DatumTretmana)
                .ToListAsync();
        }

        public async Task<Tretman?> GetByIdAsync(int id)
        {
            return await _context.Tretmani
                .Include(t => t.Termin)
                    .ThenInclude(t => t.Ljubimac)
                .Include(t => t.Termin)
                    .ThenInclude(t => t.Usluga)
                .FirstOrDefaultAsync(t => t.TretmanId == id);
        }

        public async Task AddAsync(Tretman tretman)
        {
            _context.Tretmani.Add(tretman);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Tretman tretman)
        {
            _context.Tretmani.Update(tretman);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var tretman = await _context.Tretmani.FindAsync(id);

            if (tretman != null)
            {
                _context.Tretmani.Remove(tretman);
                await _context.SaveChangesAsync();
            }
        }
    }
}
