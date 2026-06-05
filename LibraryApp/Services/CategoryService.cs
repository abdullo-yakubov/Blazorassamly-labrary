using System.Net.Http.Json;
using LibraryApp.Models;

namespace LibraryApp.Services;

public class CategoryService
{
    private readonly HttpClient _http;
    public CategoryService(HttpClient http) => _http = http;

    public async Task<List<LibraryCategoryDto>> GetAllAsync()
    {
        var result = await _http.GetFromJsonAsync<List<LibraryCategoryDto>>("api/categories");
        return result ?? new();
    }

    public async Task<List<CategoryWithBooksDto>> GetWithBooksAsync()
    {
        var result = await _http.GetFromJsonAsync<List<CategoryWithBooksDto>>("api/categories/with-books");
        return result ?? new();
    }

    public async Task<LibraryCategoryDto?> CreateAsync(CreateLibraryCategoryDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/categories", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<LibraryCategoryDto>();
    }

    public async Task UpdateAsync(int id, CreateLibraryCategoryDto dto)
    {
        var response = await _http.PutAsJsonAsync($"api/categories/{id}", dto);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/categories/{id}");
        response.EnsureSuccessStatusCode();
    }
}
