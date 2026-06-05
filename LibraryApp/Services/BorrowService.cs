using System.Net.Http.Json;
using LibraryApp.Models;

namespace LibraryApp.Services;

public class BorrowService
{
    private readonly HttpClient _http;
    public BorrowService(HttpClient http) => _http = http;

    public async Task<List<BorrowDto>> GetAllAsync()
    {
        var result = await _http.GetFromJsonAsync<List<BorrowDto>>("api/borrows");
        return result ?? new();
    }

    public async Task<List<ActiveBorrowDto>> GetActiveAsync()
    {
        var result = await _http.GetFromJsonAsync<List<ActiveBorrowDto>>("api/borrows/active");
        return result ?? new();
    }

    public async Task<BorrowDto?> CreateAsync(CreateBorrowDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/borrows", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<BorrowDto>();
    }

    public async Task ReturnBookAsync(int id)
    {
        var response = await _http.PutAsync($"api/borrows/{id}/return", null);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/borrows/{id}");
        response.EnsureSuccessStatusCode();
    }

    public async Task<List<MonthlyBorrowDto>> GetMonthlyReportAsync()
    {
        var result = await _http.GetFromJsonAsync<List<MonthlyBorrowDto>>("api/borrows/monthly-borrows");
        return result ?? new();
    }
}
