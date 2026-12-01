using System.Collections.Generic;
using System.Linq;
using Core.Abstractions;
using Core.Domain;

namespace Core.Storage;

public class InMemoryBookStore : IBookStore
{
    private readonly List<BookCopy> _books = new();
    private readonly object _sync = new();

    public void Add(BookCopy book)
    {
        lock (_sync)
            _books.Add(book);
    }

    public BookCopy? GetById(string id)
    {
        lock (_sync)
            return _books.FirstOrDefault(b => b.Id == id);
    }

    public IEnumerable<BookCopy> GetAll()
    {
        lock (_sync)
            return _books.ToList();
    }

    public void Update(BookCopy book)
    {
        lock (_sync)
        {
            var index = _books.FindIndex(b => b.Id == book.Id);
            if (index >= 0)
                _books[index] = book;
        }
    }

    public bool Remove(string id)
    {
        lock (_sync)
        {
            var index = _books.FindIndex(b => b.Id == id);
            if (index < 0) return false;
            _books.RemoveAt(index);
            return true;
        }
    }
}