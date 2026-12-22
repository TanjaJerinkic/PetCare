
using PetCare.BLL.DTOs;

namespace PetCare.BLL.Interfaces
{
    public interface IPlacanjeService
    {
        Task<List<PlacanjeDto>> GetAllAsync();
        Task<PlacanjeDto?> GetByIdAsync(int id);
        Task AddAsync(PlacanjeDto placanje);
        Task UpdateAsync(PlacanjeDto placanje);
        Task DeleteAsync(int id);
    }
}
