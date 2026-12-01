using LibrarySystem.Models.Entities;

namespace LibrarySystem.Data;

public static class InMemoryBookList

{
    public static List<Book> Books = new List<Book>
    {
        new Book { Id = 1, Title = "Bob Budowniczy", Author = "Bob B. Budowniczy", ISBN = "000-00-000-0000-1", ImageFileName = "Bob_the_builder.jpg", Tags = new() { "Budowa", "Dziecięce" } },
        new Book { Id = 2, Title = "Bob Budowniczowy", Author = "Bobiusz Bober Budowniczowy", ISBN = "000-00-000-0000-2", ImageFileName = "Bob_the_builder.jpg", Tags = new() { "Budowa", "Narzędzia" } },
        new Book { Id = 3, Title = "Bob Wybudowany", Author = "Bobby Williams Siekierka", ISBN = "000-00-000-0000-3", ImageFileName = "Bob_the_builder.jpg", Tags = new() { "Przygody", "Dziecięce" } },
        new Book { Id = 4, Title = "Bob Zburzony", Author = "Bobik Hobo Bobiszon", ISBN = "000-00-000-0000-4", ImageFileName = "Bob_the_builder.jpg", Tags = new() { "Budowa", "Przygody" } }
    };
}