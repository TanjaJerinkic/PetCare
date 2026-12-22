
using PetCare.BLL.DTOs;

namespace PetCare.BLL.Interfaces
{
    public interface IKlijentService
    {
        Task<List<KlijentDto>> GetAllAsync();
        Task<KlijentDto?> GetByIdAsync(int id);
        Task AddAsync(KlijentDto klijent);
        Task UpdateAsync(KlijentDto klijent);
        Task DeleteAsync(int id);
        Task<KlijentDto?> GetByApplicationUserIdAsync(string applicationUserId);
    }
}
