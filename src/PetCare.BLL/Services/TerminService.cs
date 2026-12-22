
using Microsoft.EntityFrameworkCore;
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

        public async Task<List<Termin>> GetAllAsync()
        {
            return await _context.Termini
                .Include(t => t.Ljubimac)
                .Include(t => t.Usluga)
                .Include(t => t.Zaposleni)
                .ToListAsync();
        }

        public async Task<Termin?> GetByIdAsync(int id)
        {
            return await _context.Termini
                .Include(t => t.Ljubimac)
                .Include(t => t.Usluga)
                .Include(t => t.Zaposleni)
                .FirstOrDefaultAsync(t => t.TerminId == id);
        }

        public async Task AddAsync(Termin termin)
        {
            _context.Termini.Add(termin);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Termin termin)
        {
            _context.Termini.Update(termin);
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

        public async Task<List<Termin>> GetByKlijentIdAsync(int klijentId)
        {
            return await _context.Termini
                .Include(t => t.Ljubimac)
                .Include(t => t.Usluga)
                .Include(t => t.Zaposleni)
                .Where(t => t.Ljubimac != null &&
                            t.Ljubimac.KlijentId == klijentId)
                .OrderByDescending(t => t.DatumVreme)
                .ToListAsync();
        }

        public async Task<List<Termin>> GetByZaposleniIdAsync(int zaposleniId)
        {
            return await _context.Termini
                .Include(t => t.Ljubimac)
                .Include(t => t.Usluga)
                .Where(t => t.ZaposleniId == zaposleniId)
                .OrderBy(t => t.DatumVreme)
                .ToListAsync();
        }
    }
}
