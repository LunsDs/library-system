using LibrarySystem.Models.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibrarySystem.Models.Entities;

public class Loan
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int BookId { get; set; }
    public LoanStatus Status { get; set; }
    public DateTime? PickupDeadline { get; set; } 
    public DateTime? DueDate { get; set; }        
    public DateTime? ReturnDate { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal PenaltyAmount { get; set; } = 0.0m;


    //relacje 
    public User? User { get; set; }
    public Book? Book { get; set; }
}