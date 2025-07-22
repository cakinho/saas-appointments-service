using CoreService.Domain.Common;
using CoreService.Domain.Enumerations;

namespace CoreService.Domain.Entities;

public abstract class User : BaseEntity
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public UserRules Rules { get; set; }
    public string Phone { get; set; }
    public bool IsActive { get; set; }
    public string BusinessId { get; set; }
    public bool IsMainProfile { get; set; }
    public Business Business { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    private User() {}

    protected User(string name, string email, string passwordHash, string phone, UserRules rules)
    {
        Name = name;
        Email = email;
        PasswordHash = passwordHash;
        Rules = rules;
        Phone = phone;
    }
}