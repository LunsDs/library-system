using System.ComponentModel.DataAnnotations.Schema;

namespace LibrarySystem.Models.Entities;

public class LibrarySettings
{
    public int Id { get; set; }
    public int ReservationPickupDays { get; set; } = 3;
    public int LoanDurationDays { get; set; } = 30;

    [Column(TypeName = "decimal(18,2)")]
    public decimal DailyPenaltyRate { get; set; } = 1.00m;

    public int MaxSimultaneousLoans { get; set; } = 5;
    public string? AnnouncementText { get; set; }
}