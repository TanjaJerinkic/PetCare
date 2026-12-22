using PetCare.BLL.DTOs;

namespace PetCare.BLL.Interfaces
{
    public interface IUslugaService
    {
        Task<List<UslugaDto>> GetAllAsync();
        Task<UslugaDto?> GetByIdAsync(int id);
        Task AddAsync(UslugaDto usluga);
        Task UpdateAsync(UslugaDto usluga);
        Task DeleteAsync(int id);

        Task<List<UslugaDto>> GetAktivneAsync();
    }
}