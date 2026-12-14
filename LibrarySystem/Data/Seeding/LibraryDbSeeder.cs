using LibrarySystem.Models.Entities;
using LibrarySystem.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Data.Seeding;

public static class LibraryDbSeeder
{
    public static async Task SeedAsync(
        LibraryDbContext dbContext,
        IPasswordHasher<User> passwordHasher,
        CancellationToken cancellationToken = default)
    {
        await dbContext.Database.MigrateAsync(cancellationToken);
        await SeedBooksAsync(dbContext, cancellationToken);
        await SeedUsersAsync(dbContext, passwordHasher, cancellationToken);
        await SeedLoansAsync(dbContext, cancellationToken);
        await SeedQueueEntriesAsync(dbContext, cancellationToken);
    }

    private static async Task SeedBooksAsync(LibraryDbContext dbContext, CancellationToken cancellationToken)
    {
        var seedBooks = new[]
        {
            new Book
            {
                Title = "Bob Budowniczy",
                Author = "Bob B. Budowniczy",
                ISBN = "000-00-000-0000-1",
                ImageFileName = "Bob_the_builder.jpg",
                Tags = new List<string> { "Budowa", "Dziecięce" }
            },
            new Book
            {
                Title = "Bob Budowniczowy",
                Author = "Bobiusz Bober Budowniczowy",
                ISBN = "000-00-000-0000-2",
                ImageFileName = "Bob_the_builder.jpg",
                Tags = new List<string> { "Budowa", "Narzędzia" }
            },
            new Book
            {
                Title = "Bob Wybudowany",
                Author = "Bobby Williams Siekierka",
                ISBN = "000-00-000-0000-3",
                ImageFileName = "Bob_the_builder.jpg",
                Tags = new List<string> { "Przygody", "Dziecięce" }
            },
            new Book
            {
                Title = "Bob Zburzony",
                Author = "Bobik Hobo Bobiszon",
                ISBN = "000-00-000-0000-4",
                ImageFileName = "Bob_the_builder.jpg",
                Tags = new List<string> { "Budowa", "Przygody" }
            }
        };

        var existingIsbns = await dbContext.Books
            .Select(book => book.ISBN)
            .ToHashSetAsync(StringComparer.OrdinalIgnoreCase, cancellationToken);
        var missingBooks = seedBooks.Where(book => existingIsbns.Add(book.ISBN)).ToList();

        if (missingBooks.Count > 0)
        {
            dbContext.Books.AddRange(missingBooks);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    private static async Task SeedUsersAsync(
        LibraryDbContext dbContext,
        IPasswordHasher<User> passwordHasher,
        CancellationToken cancellationToken)
    {
        var seedUsers = new[]
        {
            CreateUser(passwordHasher, "JanKowalski", "jan.kowalski@pwr.edu.pl", "Password123!", UserRole.Reader, true, false),
            CreateUser(passwordHasher, "AnnaNowak", "anna.nowak@biblioteka.pl", "Password123!", UserRole.Librarian, true, false),
            CreateUser(passwordHasher, "Admin", "admin@biblioteka.pl", "Admin123!", UserRole.Admin, true, false),
            CreateUser(passwordHasher, "PiotrW", "piotr.w@gmail.com", "Password123!", UserRole.Reader, true, true),
            CreateUser(passwordHasher, "MarekNowy", "marek.nowy@student.pwr.edu.pl", "Password123!", UserRole.Reader, false, false)
        };

        var existingEmails = await dbContext.Users
            .Select(user => user.Email)
            .ToHashSetAsync(StringComparer.OrdinalIgnoreCase, cancellationToken);
        var existingUsernames = await dbContext.Users
            .Select(user => user.Username)
            .ToHashSetAsync(StringComparer.OrdinalIgnoreCase, cancellationToken);
        var missingUsers = new List<User>();
        foreach (var user in seedUsers)
        {
            if (existingEmails.Contains(user.Email) || existingUsernames.Contains(user.Username))
            {
                continue;
            }

            existingEmails.Add(user.Email);
            existingUsernames.Add(user.Username);
            missingUsers.Add(user);
        }

        if (missingUsers.Count > 0)
        {
            dbContext.Users.AddRange(missingUsers);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    private static User CreateUser(
        IPasswordHasher<User> passwordHasher,
        string username,
        string email,
        string password,
        UserRole role,
        bool isApproved,
        bool isBlocked)
    {
        var user = new User
        {
            Username = username,
            Email = email,
            Role = role,
            IsApproved = isApproved,
            IsBlocked = isBlocked
        };
        user.Password = passwordHasher.HashPassword(user, password);
        return user;
    }

    private static async Task SeedLoansAsync(LibraryDbContext dbContext, CancellationToken cancellationToken)
    {
        if (await dbContext.Loans.AnyAsync(cancellationToken))
        {
            return;
        }

        var userIds = await dbContext.Users.ToDictionaryAsync(user => user.Username, user => user.Id, cancellationToken);
        var bookIds = await dbContext.Books.ToDictionaryAsync(book => book.ISBN, book => book.Id, cancellationToken);
        if (!userIds.TryGetValue("JanKowalski", out var readerId) ||
            !userIds.TryGetValue("Admin", out var adminId) ||
            !bookIds.TryGetValue("000-00-000-0000-1", out var book1Id) ||
            !bookIds.TryGetValue("000-00-000-0000-2", out var book2Id) ||
            !bookIds.TryGetValue("000-00-000-0000-3", out var book3Id) ||
            !bookIds.TryGetValue("000-00-000-0000-4", out var book4Id))
        {
            return;
        }

        var now = DateTime.Now;
        dbContext.Loans.AddRange(
            new Loan { UserId = readerId, BookId = book1Id, Status = LoanStatus.ReservedOnShelf, PickupDeadline = now.AddDays(3) },
            new Loan { UserId = readerId, BookId = book2Id, Status = LoanStatus.Active, DueDate = now.AddDays(14) },
            new Loan { UserId = readerId, BookId = book3Id, Status = LoanStatus.Active, DueDate = now.AddDays(-2) },
            new Loan { UserId = readerId, BookId = book4Id, Status = LoanStatus.Returned, DueDate = now.AddMonths(-1), ReturnDate = now.AddMonths(-1).AddDays(5) },
            new Loan { UserId = adminId, BookId = book1Id, Status = LoanStatus.ReservedOnShelf, PickupDeadline = now.AddDays(2) },
            new Loan { UserId = adminId, BookId = book2Id, Status = LoanStatus.Active, DueDate = now.AddDays(10) },
            new Loan { UserId = adminId, BookId = book3Id, Status = LoanStatus.Returned, DueDate = now.AddDays(-10), ReturnDate = now.AddDays(-12) });

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedQueueEntriesAsync(LibraryDbContext dbContext, CancellationToken cancellationToken)
    {
        if (await dbContext.BookQueueEntries.AnyAsync(cancellationToken))
        {
            return;
        }

        var userIds = await dbContext.Users.ToDictionaryAsync(user => user.Username, user => user.Id, cancellationToken);
        var bookId = await dbContext.Books
            .Where(book => book.ISBN == "000-00-000-0000-4")
            .Select(book => (int?)book.Id)
            .SingleOrDefaultAsync(cancellationToken);
        if (!userIds.TryGetValue("JanKowalski", out var readerId) ||
            !userIds.TryGetValue("AnnaNowak", out var librarianId) ||
            !userIds.TryGetValue("Admin", out var adminId) ||
            !bookId.HasValue)
        {
            return;
        }

        var joinedAt = DateTime.Now.AddDays(-3);
        dbContext.BookQueueEntries.AddRange(
            new BookQueueEntry { UserId = readerId, BookId = bookId.Value, JoinedAt = joinedAt },
            new BookQueueEntry { UserId = librarianId, BookId = bookId.Value, JoinedAt = joinedAt },
            new BookQueueEntry { UserId = adminId, BookId = bookId.Value, JoinedAt = joinedAt.AddDays(2) });

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
