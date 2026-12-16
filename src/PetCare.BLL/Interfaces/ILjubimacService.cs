using PetCare.DAL.Entities;

namespace PetCare.BLL.Interfaces
{
    public interface ILjubimacService
    {
        Task<List<Ljubimac>> GetAllAsync();
        Task<Ljubimac?> GetByIdAsync(int id);
        Task AddAsync(Ljubimac ljubimac);
        Task UpdateAsync(Ljubimac ljubimac);
        Task DeleteAsync(int id);
    }
}