using System.Text.Json.Serialization;
using CoreService.Domain.Common;
using CoreService.Domain.Enumerations;

namespace CoreService.Domain.Entities;

public class User : BaseEntity
{
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public required UserRules Rules { get; set; }
    public required string Phone { get; set; }
    public bool IsActive { get; set; } = true;
    public required string BusinessId { get; set; }
    public bool IsMainProfile { get; set; } = false;
    [JsonIgnore]
    public Business Business { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }


    public User() { }

    public User(string name, string email, string passwordHash, string phone, UserRules rules)
    {
        Name = name;
        Email = email;
        PasswordHash = passwordHash;
        Rules = rules;
        Phone = phone;
    }

// Construtor para seed
    public User(string id, DateTimeOffset createdAt) : base(id, createdAt) { }
}