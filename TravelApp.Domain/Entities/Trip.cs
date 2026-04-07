namespace TravelApp.Domain.Entities;
public class Trip {
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public Guid CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navegação
    public User CreatedByUser { get; set; } = null!;
    public ICollection<TripMember> Members { get; set; } = new List<TripMember>();
    public ICollection<TripTask> TripTasks { get; set; } = new List<TripTask>();
    public ICollection<PointTransaction> PointTransactions { get; set; } = new List<PointTransaction>();
};