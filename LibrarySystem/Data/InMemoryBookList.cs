using LibrarySystem.Models.Entities;

namespace LibrarySystem.Data;

public static class InMemoryBookList
{
    public static List<Book> Books = new List<Book>
    {
        new Book { Id = 1, Title = "Czysty Kod (Clean Code)", Author = "Robert C. Martin", ISBN = "978-83-283-0234-1" },
        new Book { Id = 2, Title = "Wzorce Projektowe (Design Patterns)", Author = "Gang of Four (GoF)", ISBN = "978-83-246-2662-5" },
        new Book { Id = 3, Title = "ASP.NET Core w akcji", Author = "Andrew Lock", ISBN = "978-83-283-7123-1" },
        new Book { Id = 4, Title = "Pragmatyczny Programista", Author = "Andrew Hunt, David Thomas", ISBN = "978-83-283-6523-0" }
    };
}