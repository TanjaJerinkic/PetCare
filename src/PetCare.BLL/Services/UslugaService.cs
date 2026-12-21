
using Microsoft.EntityFrameworkCore;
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

        public async Task<List<Usluga>> GetAllAsync()
        {
            return await _context.Usluge.ToListAsync();
        }

        public async Task<Usluga?> GetByIdAsync(int id)
        {
            return await _context.Usluge.FindAsync(id);
        }

        public async Task AddAsync(Usluga usluga)
        {
            _context.Usluge.Add(usluga);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Usluga usluga)
        {
            _context.Usluge.Update(usluga);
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

        // Vraca samo aktivne usluge
        public async Task<List<Usluga>> GetAktivneAsync()
        {
            return await _context.Usluge
                .Where(u => u.Aktivna)
                .ToListAsync();
        }
    }
}
