
using PetCare.DAL.Entities;

namespace PetCare.BLL.Interfaces
{
    public interface ITretmanService
    {
        Task<List<Tretman>> GetAllAsync();
        Task<Tretman?> GetByIdAsync(int id);
        Task AddAsync(Tretman tretman);
        Task UpdateAsync(Tretman tretman);
        Task DeleteAsync(int id);
    }
}
