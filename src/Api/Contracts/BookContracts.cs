using Core.Domain;

namespace Api.Contracts;

public sealed record BookDto(
    string Id,
    string Isbn,
    string Title,
    string Author,
    int Year,
    int Copies,
    bool IsIssued);

public sealed record SaveBookRequest(
    string Isbn,
    string Title,
    string Author,
    int Year,
    int Copies)
{
    public bool TryValidate(out Dictionary<string, string[]> errors)
    {
        var found = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(Isbn) || Isbn.Length > 32)
            found[nameof(Isbn)] = ["ISBN обов'язковий, до 32 символів."];

        if (string.IsNullOrWhiteSpace(Title) || Title.Length > 200)
            found[nameof(Title)] = ["Назва обов'язкова, до 200 символів."];

        if (string.IsNullOrWhiteSpace(Author) || Author.Length > 120)
            found[nameof(Author)] = ["Автор обов'язковий, до 120 символів."];

        if (Year < 1450 || Year > DateTime.UtcNow.Year + 1)
            found[nameof(Year)] = [$"Рік видання має бути від 1450 до {DateTime.UtcNow.Year + 1}."];

        if (Copies <= 0)
            found[nameof(Copies)] = ["Кількість примірників має бути додатним числом (> 0)."];

        errors = found;
        return found.Count == 0;
    }
}

public static class BookMappingExtensions
{
    public static BookDto ToDto(this BookCopy book, BookMetadata meta) =>
        new(book.Id, book.Isbn, meta.Title, meta.Author, meta.Year, meta.Copies, book.IsIssued);
}

public sealed record BookMetadata(string Title, string Author, int Year, int Copies);
