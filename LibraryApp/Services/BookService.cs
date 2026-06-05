using System.Net.Http.Json;
using LibraryApp.Models;

namespace LibraryApp.Services;

public class BookService
{
    private readonly HttpClient _http;
    public BookService(HttpClient http) => _http = http;

    public async Task<PagedResult<BookDto>> GetPagedAsync(
        string? search = null, int? categoryId = null, int page = 1, int pageSize = 100)
    {
        var url = $"api/books?Page={page}&PageSize={pageSize}";
        if (!string.IsNullOrWhiteSpace(search))
            url += $"&SearchTerm={Uri.EscapeDataString(search)}";
        if (categoryId.HasValue)
            url += $"&CategoryId={categoryId}";

        var result = await _http.GetFromJsonAsync<PagedResult<BookDto>>(url);
        return result ?? new PagedResult<BookDto>();
    }

    public async Task<BookDto?> GetByIdAsync(int id) =>
        await _http.GetFromJsonAsync<BookDto>($"api/books/{id}");

    public async Task<BookDetailsDto?> GetDetailsAsync(int id) =>
        await _http.GetFromJsonAsync<BookDetailsDto>($"api/books/details/{id}");

    public async Task<List<TopBorrowedBookDto>> GetTopBorrowedAsync()
    {
        var result = await _http.GetFromJsonAsync<List<TopBorrowedBookDto>>("api/books/top-borrowed");
        return result ?? new();
    }

    public async Task<BookDto?> CreateAsync(CreateBookDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/books", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<BookDto>();
    }

    public async Task UpdateAsync(int id, CreateBookDto dto)
    {
        var response = await _http.PutAsJsonAsync($"api/books/{id}", dto);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/books/{id}");
        response.EnsureSuccessStatusCode();
    }
}
