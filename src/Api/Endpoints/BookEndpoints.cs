using System.Collections.Concurrent;
using System.Security.Cryptography;
using Api.Contracts;
using Core.Abstractions;
using Core.Domain;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Api.Endpoints;

public static class BookEndpoints
{
    // Thread-safe metadata companion dictionary until EF Core replaces storage in Lab 11
    private static readonly ConcurrentDictionary<string, BookMetadata> Metadata = new();

    public static void MapBooks(this WebApplication app)
    {
        var group = app.MapGroup("/api/books").WithTags("Books");

        // 1. GET /api/books (supports optional ?author=... filter per Library domain variant)
        group.MapGet("/", (string? author, IBookStore store) =>
        {
            var items = store.GetAll()
                .Select(b => b.ToDto(GetOrDefaultMeta(b)))
                .Where(dto => string.IsNullOrWhiteSpace(author) ||
                              dto.Author.Contains(author, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return TypedResults.Ok(items);
        });

        // 2. GET /api/books/{id}
        group.MapGet("/{id}", Results<Ok<BookDto>, NotFound> (string id, IBookStore store) =>
            store.GetById(id) is { } found
                ? TypedResults.Ok(found.ToDto(GetOrDefaultMeta(found)))
                : TypedResults.NotFound());

        // 3. POST /api/books
        group.MapPost("/", Results<Created<BookDto>, ValidationProblem> (SaveBookRequest request, IBookStore store) =>
        {
            if (!request.TryValidate(out var errors))
                return TypedResults.ValidationProblem(errors);

            var id = Convert.ToHexString(RandomNumberGenerator.GetBytes(4)).ToLowerInvariant();
            var created = BookCopy.Create(id, request.Isbn.Trim());
            var meta = new BookMetadata(request.Title.Trim(), request.Author.Trim(), request.Year, request.Copies);

            Metadata[id] = meta;
            store.Add(created);

            return TypedResults.Created($"/api/books/{created.Id}", created.ToDto(meta));
        });

        // 4. PUT /api/books/{id}
        group.MapPut("/{id}", Results<Ok<BookDto>, NotFound, ValidationProblem> (
            string id, SaveBookRequest request, IBookStore store) =>
        {
            if (!request.TryValidate(out var errors))
                return TypedResults.ValidationProblem(errors);

            var existing = store.GetById(id);
            if (existing is null)
                return TypedResults.NotFound();

            var replacement = BookCopy.Create(id, request.Isbn.Trim());
            replacement.IsIssued = existing.IsIssued;
            var meta = new BookMetadata(request.Title.Trim(), request.Author.Trim(), request.Year, request.Copies);

            Metadata[id] = meta;
            store.Update(replacement);

            return TypedResults.Ok(replacement.ToDto(meta));
        });

        // 5. DELETE /api/books/{id}
        group.MapDelete("/{id}", Results<NoContent, NotFound> (string id, IBookStore store) =>
        {
            if (!store.Remove(id))
                return TypedResults.NotFound();

            Metadata.TryRemove(id, out _);
            return TypedResults.NoContent();
        });
    }

    private static BookMetadata GetOrDefaultMeta(BookCopy b) =>
        Metadata.GetOrAdd(b.Id, _ => new BookMetadata($"Книга ({b.Isbn})", "Невідомий автор", 2024, 1));
}
