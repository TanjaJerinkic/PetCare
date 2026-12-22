using PetCare.BLL.DTOs;

namespace PetCare.BLL.Interfaces
{
    public interface IZaposleniService
    {
        Task<List<ZaposleniDto>> GetAllAsync();
        Task<ZaposleniDto?> GetByIdAsync(int id);
        Task<ZaposleniDto?> GetByApplicationUserIdAsync(string applicationUserId);
        Task AddAsync(ZaposleniDto zaposleni);
        Task UpdateAsync(ZaposleniDto zaposleni);
        Task DeleteAsync(int id);
        Task<List<ZaposleniDto>> GetAktivniAsync();
    }
}