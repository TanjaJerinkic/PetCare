using PetCare.BLL.DTOs;

namespace PetCare.BLL.Interfaces
{
    public interface ITretmanService
    {
        Task<List<TretmanDto>> GetAllAsync();
        Task<TretmanDto?> GetByIdAsync(int id);
        Task AddAsync(TretmanDto tretman);
        Task UpdateAsync(TretmanDto tretman);
        Task DeleteAsync(int id);
    }
}