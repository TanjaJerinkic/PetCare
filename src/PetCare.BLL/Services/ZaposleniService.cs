using Microsoft.EntityFrameworkCore;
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

        public async Task<List<Zaposleni>> GetAllAsync()
        {
            return await _context.Zaposleni.ToListAsync();
        }

        public async Task<Zaposleni?> GetByIdAsync(int id)
        {
            return await _context.Zaposleni.FindAsync(id);
        }

        public async Task<Zaposleni?> GetByApplicationUserIdAsync(string applicationUserId)
        {
            return await _context.Zaposleni
                .FirstOrDefaultAsync(z => z.ApplicationUserId == applicationUserId);
        }

        public async Task AddAsync(Zaposleni zaposleni)
        {
            _context.Zaposleni.Add(zaposleni);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Zaposleni zaposleni)
        {
            _context.Zaposleni.Update(zaposleni);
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

        public async Task<List<Zaposleni>> GetAktivniAsync()
        {
            return await _context.Zaposleni
                .Where(z => z.Aktivan)
                .ToListAsync();
        }
    }
}