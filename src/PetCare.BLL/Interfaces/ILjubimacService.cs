using PetCare.BLL.DTOs;

namespace PetCare.BLL.Interfaces
{
    public interface ILjubimacService
    {
        Task<List<LjubimacDto>> GetAllAsync();
        Task<LjubimacDto?> GetByIdAsync(int id);
        Task AddAsync(LjubimacDto ljubimac);
        Task UpdateAsync(LjubimacDto ljubimac);
        Task DeleteAsync(int id);

        Task<List<LjubimacDto>> GetByKlijentIdAsync(int klijentId);
        Task AddForKlijentAsync(LjubimacDto ljubimac, int klijentId);
    }
}