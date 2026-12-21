
using Microsoft.EntityFrameworkCore;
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

        public async Task<List<Ljubimac>> GetAllAsync()
        {
            return await _context.Ljubimci
                .Include(l => l.Klijent)
                .ToListAsync();
        }

        public async Task<Ljubimac?> GetByIdAsync(int id)
        {
            return await _context.Ljubimci
                .Include(l => l.Klijent)
                .FirstOrDefaultAsync(l => l.LjubimacId == id);
        }

        public async Task AddAsync(Ljubimac ljubimac)
        {
            _context.Ljubimci.Add(ljubimac);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Ljubimac ljubimac)
        {
            _context.Ljubimci.Update(ljubimac);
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

        // Prikaz samo ljubimaca izabranog klijenta
        public async Task<List<Ljubimac>> GetByKlijentIdAsync(int klijentId)
        {
            return await _context.Ljubimci
                .Where(l => l.KlijentId == klijentId)
                .ToListAsync();
        }

        // Dodavanje ljubimca za konkretnog klijenta
        public async Task AddForKlijentAsync(Ljubimac ljubimac, int klijentId)
        {
            ljubimac.KlijentId = klijentId;

            _context.Ljubimci.Add(ljubimac);
            await _context.SaveChangesAsync();
        }
    }
}
