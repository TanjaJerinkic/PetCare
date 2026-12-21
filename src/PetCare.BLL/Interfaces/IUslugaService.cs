
using PetCare.DAL.Entities;

namespace PetCare.BLL.Interfaces
{
    public interface IUslugaService
    {
        Task<List<Usluga>> GetAllAsync();
        Task<Usluga?> GetByIdAsync(int id);
        Task AddAsync(Usluga usluga);
        Task UpdateAsync(Usluga usluga);
        Task DeleteAsync(int id);

        Task<List<Usluga>> GetAktivneAsync();
    }
}
