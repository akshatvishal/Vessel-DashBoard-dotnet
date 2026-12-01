using Vessels_crud.Models.Entities;
namespace Vessels_crud.Data;

public interface IVesselRepository
{
    Task<IEnumerable<Vessel>> GetAllAsync();
    Task<Vessel?> GetByIdAsync(Guid id);
    Task<int> CreateAsync(Vessel vessel);
    Task<int> UpdateAsync(Vessel vessel);
    Task<int> DeleteAsync(Guid id);
}
