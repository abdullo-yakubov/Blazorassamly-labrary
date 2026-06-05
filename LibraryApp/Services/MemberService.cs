using System.Net.Http.Json;
using LibraryApp.Models;

namespace LibraryApp.Services;

public class MemberService
{
    private readonly HttpClient _http;
    public MemberService(HttpClient http) => _http = http;

    public async Task<List<MemberDto>> GetAllAsync()
    {
        var result = await _http.GetFromJsonAsync<List<MemberDto>>("api/members");
        return result ?? new();
    }

    public async Task<MemberDto?> CreateAsync(CreateMemberDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/members", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<MemberDto>();
    }

    public async Task UpdateAsync(int id, CreateMemberDto dto)
    {
        var response = await _http.PutAsJsonAsync($"api/members/{id}", dto);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/members/{id}");
        response.EnsureSuccessStatusCode();
    }

    public async Task<List<TopReaderDto>> GetTopReadersAsync()
    {
        var result = await _http.GetFromJsonAsync<List<TopReaderDto>>("api/members/top-readers");
        return result ?? new();
    }
}
