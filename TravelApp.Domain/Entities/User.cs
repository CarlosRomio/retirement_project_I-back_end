namespace TravelApp.Domain.Entities;
public class User
{
    public string ExternalId { get; set; } = null!;
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public DateTime CreatedAt { get; set; }

    // Navegação
    public ICollection<TripMember> TripMembers { get; set; } = new List<TripMember>();
    public ICollection<TaskAssignment> TaskAssignments { get; set; } = new List<TaskAssignment>();
    public ICollection<PointTransaction> PointTransactions { get; set; } = new List<PointTransaction>();
}