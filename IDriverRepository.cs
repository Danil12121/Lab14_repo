using TaxiParkMobile.Models;

namespace TaxiParkMobile.Services;

public interface IDriverRepository
{
    Task<List<Driver>> GetAllAsync();
    Task<Driver?> GetByIdAsync(int id);
    Task AddAsync(Driver driver);
    Task UpdateAsync(Driver driver);
    Task DeleteAsync(Driver driver);
}