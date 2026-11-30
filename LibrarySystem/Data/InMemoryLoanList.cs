using LibrarySystem.Models.Entities;
using LibrarySystem.Models.Enums;

namespace LibrarySystem.Data;

public static class InMemoryLoanList
{
    public static List<Loan> Loans = new List<Loan>
    {
        new Loan
        {
            Id = 1,
            UserId = 1,
            BookId = 1, 
            Status = LoanStatus.ReservedOnShelf,
            PickupDeadline = DateTime.Now.AddDays(3)
        },

        new Loan
        {
            Id = 2,
            UserId = 1,
            BookId = 2, 
            Status = LoanStatus.Active,
            DueDate = DateTime.Now.AddDays(14)
        },

        new Loan
        {
            Id = 3,
            UserId = 1,
            BookId = 3, 
            Status = LoanStatus.Active,
            DueDate = DateTime.Now.AddDays(-2)
        },
        new Loan
        {
            Id = 4,
            UserId = 1,
            BookId = 4, 
            Status = LoanStatus.Returned,
            DueDate = DateTime.Now.AddMonths(-1),
            ReturnDate = DateTime.Now.AddMonths(-1).AddDays(5),
            PenaltyAmount = 0.0m
        },
         new Loan
        {
            Id = 5,
            UserId = 3,
            BookId = 1,
            Status = LoanStatus.ReservedOnShelf,
            PickupDeadline = DateTime.Now.AddDays(2) 
        },
        new Loan
        {
            Id = 6,
            UserId = 3,
            BookId = 2,
            Status = LoanStatus.Active,
            DueDate = DateTime.Now.AddDays(10) 
        },
        new Loan
        {
            Id = 7,
            UserId = 3,
            BookId = 3,
            Status = LoanStatus.Returned,
            DueDate = DateTime.Now.AddDays(-10),
            ReturnDate = DateTime.Now.AddDays(-12),
            PenaltyAmount = 0.0m 
        }
    };
}