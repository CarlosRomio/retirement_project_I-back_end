namespace TravelApp.Domain.Entities;
public class TripMember {
    public Guid Id { get; set; }
    public Guid TripId { get; set; }
    public Guid UserId { get; set; }
    public string Role { get; set; } = "member";
    public DateTime JoinedAt { get; set; }

    // Navegação
    public Trip Trip { get; set; } = null!;
    public User User { get; set; } = null!;
}