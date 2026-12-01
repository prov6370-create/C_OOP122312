using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Library library = CreateLibrary();

        library.ShowAllBooks();
        library.ShowAllReaders();
        library.ShowAvailableBooks();
        library.ShowBorrowedBooks();

        Console.WriteLine("\n--- Видаємо книгу ---");
        library.BorrowBook(readerId: 1, bookId: 2);
        library.ShowAllReaders();

        Console.WriteLine("\n--- Спроба видати ту саму книгу іншому читачеві ---");
        library.BorrowBook(readerId: 2, bookId: 2);

        Console.WriteLine("\n--- Повернення книги ---");
        library.ReturnBook(readerId: 1, bookId: 2);

        Console.WriteLine("\n--- Доступні книги після повернення ---");
        library.ShowAvailableBooks();
    }

    static Library CreateLibrary()
    {
        Library library = new Library();

        library.AddBook(new Book(1, "Кобзар", "Тарас Шевченко"));
        library.AddBook(new Book(2, "Лісова пісня", "Леся Українка"));
        library.AddBook(new Book(3, "Тигролови", "Іван Багряний"));

        library.AddReader(new Reader(1, "Олена"));
        library.AddReader(new Reader(2, "Андрій"));

        return library;
    }
}

class Book
{
    public int Id { get; }
    public string Title { get; }
    public string Author { get; }
    public bool IsAvailable { get; private set; }

    public Book(int id, string title, string author)
    {
        Id = id;
        Title = title;
        Author = author;
        IsAvailable = true;
    }

    internal void MarkAsBorrowed() => IsAvailable = false;

    internal void MarkAsReturned() => IsAvailable = true;
}

class Reader
{
    private readonly List<Book> _books = new List<Book>();

    public int Id { get; }
    public string Name { get; }
    public IReadOnlyList<Book> BorrowedBooks => _books.AsReadOnly();

    public Reader(int id, string name)
    {
        Id = id;
        Name = name;
    }

    internal bool HasBorrowedBook(int bookId) => _books.Exists(b => b.Id == bookId);

    internal void AddBorrowedBook(Book book) => _books.Add(book);

    internal bool RemoveBorrowedBook(int bookId) => _books.RemoveAll(b => b.Id == bookId) > 0;
}

class Library
{
    private readonly Dictionary<int, Book> _books = new Dictionary<int, Book>();
    private readonly Dictionary<int, Reader> _readers = new Dictionary<int, Reader>();

    public void AddBook(Book book)
    {
        if (book.Id <= 0 || _books.ContainsKey(book.Id))
        {
            Console.WriteLine($"Помилка: книгу з ID {book.Id} не додано. ID має бути додатним і унікальним.");
            return;
        }

        _books.Add(book.Id, book);
    }

    public void AddReader(Reader reader)
    {
        if (reader.Id <= 0 || _readers.ContainsKey(reader.Id))
        {
            Console.WriteLine($"Помилка: читача з ID {reader.Id} не додано. ID має бути додатним і унікальним.");
            return;
        }

        _readers.Add(reader.Id, reader);
    }

    public void BorrowBook(int readerId, int bookId)
    {
        if (!TryFind(readerId, bookId, out Reader reader, out Book book))
            return;

        if (!book.IsAvailable)
        {
            Console.WriteLine($"Помилка: книга «{book.Title}» вже видана.");
            return;
        }

        book.MarkAsBorrowed();
        reader.AddBorrowedBook(book);
        Console.WriteLine($"Читач {reader.Name} взяв книгу «{book.Title}».");
    }

    public void ReturnBook(int readerId, int bookId)
    {
        if (!TryFind(readerId, bookId, out Reader reader, out Book book))
            return;

        if (!reader.HasBorrowedBook(bookId))
        {
            Console.WriteLine($"Помилка: читач {reader.Name} не орендував книгу «{book.Title}».");
            return;
        }

        reader.RemoveBorrowedBook(bookId);
        book.MarkAsReturned();
        Console.WriteLine($"Читач {reader.Name} повернув книгу «{book.Title}».");
    }

    public void ShowAllBooks()
    {
        Console.WriteLine("\n--- Усі книги ---");

        foreach (Book book in _books.Values)
        {
            string status = book.IsAvailable ? "доступна" : "в оренді";
            Console.WriteLine($"ID: {book.Id}, «{book.Title}», автор: {book.Author}, статус: {status}");
        }
    }

    public void ShowAllReaders()
    {
        Console.WriteLine("\n--- Усі читачі ---");

        foreach (Reader reader in _readers.Values)
        {
            string titles = reader.BorrowedBooks.Count == 0
                ? "немає"
                : string.Join(", ", reader.BorrowedBooks.Select(b => $"«{b.Title}»"));

            Console.WriteLine($"ID: {reader.Id}, ім’я: {reader.Name}, книги: {titles}");
        }
    }

    public void ShowAvailableBooks()
    {
        Console.WriteLine("\n--- Доступні книги ---");
        List<Book> available = _books.Values.Where(b => b.IsAvailable).ToList();

        if (available.Count == 0)
            Console.WriteLine("Доступних книг немає.");

        foreach (Book book in available)
            Console.WriteLine($"ID: {book.Id}, «{book.Title}» — {book.Author}");
    }

    public void ShowBorrowedBooks()
    {
        Console.WriteLine("\n--- Книги в оренді ---");

        if (_books.Values.All(b => b.IsAvailable))
        {
            Console.WriteLine("Зараз книги не орендуються.");
            return;
        }

        foreach (Reader reader in _readers.Values)
        {
            foreach (Book book in reader.BorrowedBooks)
                Console.WriteLine($"«{book.Title}» — читач: {reader.Name}");
        }
    }

    // Пошук читача та книги з виведенням помилки
    private bool TryFind(int readerId, int bookId, out Reader reader, out Book book)
    {
        book = null;

        if (!_readers.TryGetValue(readerId, out reader))
        {
            Console.WriteLine($"Помилка: читача з ID {readerId} не знайдено.");
            return false;
        }

        if (!_books.TryGetValue(bookId, out book))
        {
            Console.WriteLine($"Помилка: книгу з ID {bookId} не знайдено.");
            return false;
        }

        return true;
    }
}
