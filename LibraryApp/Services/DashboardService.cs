using System.Net.Http.Json;
using LibraryApp.Models;

namespace LibraryApp.Services;

public class DashboardService
{
    private readonly HttpClient _http;
    public DashboardService(HttpClient http) => _http = http;

    public async Task<DashboardStats?> GetStatsAsync() =>
        await _http.GetFromJsonAsync<DashboardStats>("api/dashboard/statistics");

    public async Task<List<ActiveBorrowDto>> GetActiveBorrowsAsync()
    {
        var result = await _http.GetFromJsonAsync<List<ActiveBorrowDto>>("api/borrows/active");
        return result ?? new();
    }

    public async Task<List<TopBorrowedBookDto>> GetTopBorrowedAsync()
    {
        var result = await _http.GetFromJsonAsync<List<TopBorrowedBookDto>>("api/books/top-borrowed");
        return result ?? new();
    }

    public async Task<List<MonthlyBorrowDto>> GetMonthlyReportAsync()
    {
        var result = await _http.GetFromJsonAsync<List<MonthlyBorrowDto>>("api/borrows/monthly-borrows");
        return result ?? new();
    }
}
