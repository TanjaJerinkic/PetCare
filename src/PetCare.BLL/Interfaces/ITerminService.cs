using PetCare.DAL.Entities;

namespace PetCare.BLL.Interfaces
{
    public interface ITerminService
    {
        Task<List<Termin>> GetAllAsync();
        Task<Termin?> GetByIdAsync(int id);
        Task AddAsync(Termin termin);
        Task UpdateAsync(Termin termin);
        Task DeleteAsync(int id);

        Task<List<Termin>> GetByKlijentIdAsync(int klijentId);
        Task<List<Termin>> GetByZaposleniIdAsync(int zaposleniId);
    }
}