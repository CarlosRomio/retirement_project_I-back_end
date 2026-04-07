namespace TravelApp.Domain.Entities;
public class TripTask {
    public Guid Id { get; set; }
    public Guid TripId { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public int PointsReward { get; set; }
    public Guid CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navegação
    public Trip Trip { get; set; } = null!;
    public User CreatedByUser { get; set; } = null!;
    public ICollection<TaskAssignment> Assignments { get; set; } = new List<TaskAssignment>();
}