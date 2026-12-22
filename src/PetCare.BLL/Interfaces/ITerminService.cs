
using PetCare.BLL.DTOs;

namespace PetCare.BLL.Interfaces
{
    public interface ITerminService
    {
        Task<List<TerminDto>> GetAllAsync();
        Task<TerminDto?> GetByIdAsync(int id);
        Task AddAsync(TerminDto termin);
        Task UpdateAsync(TerminDto termin);
        Task DeleteAsync(int id);
        Task<List<TerminDto>> GetByKlijentIdAsync(int klijentId);
        Task<List<TerminDto>> GetByZaposleniIdAsync(int zaposleniId);
        Task<string?> ZakaziZaKlijentaAsync(TerminDto termin, int klijentId);
    }
}
