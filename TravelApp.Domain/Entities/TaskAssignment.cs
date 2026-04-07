namespace TravelApp.Domain.Entities;
public class TaskAssignment {
    public Guid Id { get; set; }
    public Guid TaskId { get; set; }
    public Guid UserId { get; set; }
    public DateTime AssignedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    // Navegação
    public TripTask TripTask { get; set; } = null!;
    public User User { get; set; } = null!;
}