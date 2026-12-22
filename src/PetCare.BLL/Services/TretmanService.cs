using Microsoft.EntityFrameworkCore;
using PetCare.BLL.DTOs;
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

        public async Task<List<TretmanDto>> GetAllAsync()
        {
            return await _context.Tretmani
                .OrderByDescending(t => t.DatumTretmana)
                .Select(t => new TretmanDto
                {
                    TretmanId = t.TretmanId,
                    Opis = t.Opis,
                    Napomena = t.Napomena,
                    DatumTretmana = t.DatumTretmana,
                    TerminId = t.TerminId,
                    ImeLjubimca = t.Termin != null &&
                                  t.Termin.Ljubimac != null
                        ? t.Termin.Ljubimac.Ime : string.Empty,
                    NazivUsluge = t.Termin != null &&
                                  t.Termin.Usluga != null
                        ? t.Termin.Usluga.Naziv : string.Empty
                })
                .ToListAsync();
        }

        public async Task<TretmanDto?> GetByIdAsync(int id)
        {
            return await _context.Tretmani
                .Where(t => t.TretmanId == id)
                .Select(t => new TretmanDto
                {
                    TretmanId = t.TretmanId,
                    Opis = t.Opis,
                    Napomena = t.Napomena,
                    DatumTretmana = t.DatumTretmana,
                    TerminId = t.TerminId,
                    ImeLjubimca = t.Termin != null &&
                                  t.Termin.Ljubimac != null
                        ? t.Termin.Ljubimac.Ime : string.Empty,
                    NazivUsluge = t.Termin != null &&
                                  t.Termin.Usluga != null
                        ? t.Termin.Usluga.Naziv : string.Empty
                })
                .FirstOrDefaultAsync();
        }

        public async Task AddAsync(TretmanDto tretman)
        {
            var noviTretman = new Tretman
            {
                Opis = tretman.Opis,
                Napomena = tretman.Napomena,
                DatumTretmana = tretman.DatumTretmana,
                TerminId = tretman.TerminId
            };

            _context.Tretmani.Add(noviTretman);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TretmanDto tretman)
        {
            var postojeciTretman = await _context.Tretmani
                .FindAsync(tretman.TretmanId);

            if (postojeciTretman == null)
                return;

            postojeciTretman.Opis = tretman.Opis;
            postojeciTretman.Napomena = tretman.Napomena;
            postojeciTretman.DatumTretmana = tretman.DatumTretmana;
            postojeciTretman.TerminId = tretman.TerminId;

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