using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using TaxiParkMobile.Data;
using TaxiParkMobile.Models;

namespace TaxiParkMobile.Services;

public class DriverDbRepository : IDriverRepository
{
    private readonly TaxiDbContext _context;

    public DriverDbRepository(TaxiDbContext context)
    {
        _context = context;
    }

    public async Task<List<Driver>> GetAllAsync()
    {
        return await _context.Drivers.AsNoTracking().ToListAsync();
    }

    public async Task<Driver?> GetByIdAsync(int id)
    {
        return await _context.Drivers.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task AddAsync(Driver driver)
    {
        _context.Drivers.Add(driver);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Driver driver)
    {
        _context.Drivers.Update(driver);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Driver driver)
    {
        _context.Drivers.Remove(driver);
        await _context.SaveChangesAsync();
    }
}

public class DriverApiRepository : IDriverRepository
{
    private readonly HttpClient _httpClient;
    
    private readonly JsonSerializerOptions _options;

    public DriverApiRepository()
    {
        string baseUrl = "http://10.0.2.2:5107"; 
        
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(baseUrl)
        };
        
        _options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
    }

    public async Task<List<Driver>> GetAllAsync()
    {
        var response = await _httpClient.GetAsync("api/drivers");
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<List<Driver>>(_options) ?? new List<Driver>();
        }
        return new List<Driver>();
    }

    public async Task<Driver?> GetByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Driver>($"api/drivers/{id}", _options);
    }

    public async Task AddAsync(Driver driver)
    {
        await _httpClient.PostAsJsonAsync("api/drivers", driver);
    }

    public async Task UpdateAsync(Driver driver)
    {
        await _httpClient.PutAsJsonAsync($"api/drivers/{driver.Id}", driver);
    }

    public async Task DeleteAsync(Driver driver)
    {
        await _httpClient.DeleteAsync($"api/drivers/{driver.Id}");
    }
}