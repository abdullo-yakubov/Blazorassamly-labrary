namespace LibraryApp.Models;

// Auth
public record LoginRequest(string Username, string Password);
public record RegisterRequest(string Username, string Password, string Role = "User");
public record TokenResponse(string Token, string Username, string Role);

// Books
public record BookDto(int Id, string Title, string Author, decimal Price, int PublishedYear, int CategoryId);
public record CreateBookDto(string Title, string Author, decimal Price, int PublishedYear, int CategoryId);
public record BookDetailsDto(int Id, string Title, string Category, List<BorrowDto> Borrows);
public record TopBorrowedBookDto(string BookTitle, int TotalBorrows);

// Categories
public record LibraryCategoryDto(int Id, string Name, string? Description);
public record CreateLibraryCategoryDto(string Name, string? Description);
public record CategoryWithBooksDto(int CategoryId, string CategoryName, List<BookDto> Books);

// Members
public record MemberDto(int Id, string FullName, string Email, DateTime RegisteredAt);
public record CreateMemberDto(string FullName, string Email);
public record TopReaderDto(string FullName, int TotalBorrows);

// Borrows
public record BorrowDto(int Id, int BookId, int MemberId, DateTime BorrowDate, DateTime? ReturnDate);
public record CreateBorrowDto(int BookId, int MemberId);
public record ActiveBorrowDto(int Id, string BookTitle, string MemberName, DateTime BorrowDate);
public record MonthlyBorrowDto(string Month, int Count);

// Dashboard
public record DashboardStats(int TotalBooks, int TotalMembers, int ActiveBorrows, decimal TotalRevenue);

// Pagination
public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
}

// UI helpers
public static class BookColors
{
    private static readonly string[] Palette =
    {
        "#8B4513", "#1B4F8A", "#2C5F2E", "#6B2D5E", "#8B6914",
        "#3D3D3D", "#8B0000", "#2E4057", "#4A7C59", "#7D4E57",
        "#1C3557", "#A0522D", "#556B2F", "#6B3A2A", "#5C4033"
    };

    public static string ForId(int id) => Palette[Math.Abs(id) % Palette.Length];
    public static string[] All => Palette;
}

public static class MemberColors
{
    private static readonly string[] Palette =
    {
        "#1B4F8A", "#2C5F2E", "#6B2D5E", "#8B4513", "#1C3557",
        "#4A7C59", "#7D4E57", "#A0522D", "#3D3D3D", "#8B6914"
    };

    public static string ForName(string name)
    {
        var idx = (name.Length > 0 ? name[0] : 'A') % Palette.Length;
        return Palette[idx];
    }
}
