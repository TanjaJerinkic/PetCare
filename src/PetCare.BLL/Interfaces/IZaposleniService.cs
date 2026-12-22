using PetCare.DAL.Entities;

namespace PetCare.BLL.Interfaces
{
    public interface IZaposleniService
    {
        Task<List<Zaposleni>> GetAllAsync();
        Task<Zaposleni?> GetByIdAsync(int id);
        Task<Zaposleni?> GetByApplicationUserIdAsync(string applicationUserId);

        Task AddAsync(Zaposleni zaposleni);
        Task UpdateAsync(Zaposleni zaposleni);
        Task DeleteAsync(int id);

        Task<List<Zaposleni>> GetAktivniAsync();
    }
}