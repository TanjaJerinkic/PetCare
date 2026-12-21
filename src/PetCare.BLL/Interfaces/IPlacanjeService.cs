
using PetCare.DAL.Entities;

namespace PetCare.BLL.Interfaces
{
    public interface IPlacanjeService
    {
        Task<List<Placanje>> GetAllAsync();
        Task<Placanje?> GetByIdAsync(int id);
        Task AddAsync(Placanje placanje);
        Task UpdateAsync(Placanje placanje);
        Task DeleteAsync(int id);
    }
}
