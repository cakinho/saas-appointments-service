namespace CoreService.Domain.Common;

public abstract class BaseEntity
{    public string Id { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    // Construtor padrão para runtime
    protected BaseEntity()
    {
        Id = Guid.NewGuid().ToString();
        CreatedAt = DateTimeOffset.UtcNow;
    }

    // Construtor para seed, para passar valores fixos
    protected BaseEntity(string id, DateTimeOffset createdAt)
    {
        Id = id;
        CreatedAt = createdAt;
    }
}