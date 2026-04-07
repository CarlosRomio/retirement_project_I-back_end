namespace TravelApp.Domain.Entities;
public class PointTransaction {
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid TripId { get; set; }
    public int Amount { get; set; }
    public string Type { get; set; } = null!;
    public Guid? ReferenceId { get; set; }
    public string? ReferenceType { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navegação
    public User User { get; set; } = null!;
    public Trip Trip { get; set; } = null!;
}