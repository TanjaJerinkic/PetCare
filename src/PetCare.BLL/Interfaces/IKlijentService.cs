
using PetCare.DAL.Entities;

namespace PetCare.BLL.Interfaces
{
    public interface IKlijentService
    {
        Task<List<Klijent>> GetAllAsync();
        Task<Klijent?> GetByIdAsync(int id);
        Task AddAsync(Klijent klijent);
        Task UpdateAsync(Klijent klijent);
        Task DeleteAsync(int id);

        Task<Klijent?> GetByApplicationUserIdAsync(string applicationUserId);
    }
}
