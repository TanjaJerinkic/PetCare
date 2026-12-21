
using Microsoft.EntityFrameworkCore;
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

        public async Task<List<Klijent>> GetAllAsync()
        {
            return await _context.Klijenti.ToListAsync();
        }

        public async Task<Klijent?> GetByIdAsync(int id)
        {
            return await _context.Klijenti.FindAsync(id);
        }

        public async Task AddAsync(Klijent klijent)
        {
            _context.Klijenti.Add(klijent);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Klijent klijent)
        {
            _context.Klijenti.Update(klijent);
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

        // Pronalazi klijenta na osnovu njegovog korisnickog naloga
        public async Task<Klijent?> GetByApplicationUserIdAsync(string applicationUserId)
        {
            return await _context.Klijenti
                .FirstOrDefaultAsync(k => k.ApplicationUserId == applicationUserId);
        }
    }
}
