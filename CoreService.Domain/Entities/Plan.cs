using CoreService.Domain.Common;

namespace CoreService.Domain.Entities;

public class Plan : BaseEntity
{
    public string Name { get; set; }
    public int MaxProfessionals { get; set; }
    public int MaxService { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }

    public IList<Business> Businesses { get; set; } = [];

     // Construtor para seed
    public Plan(string id, DateTimeOffset createdAt) : base(id, createdAt) { }
}