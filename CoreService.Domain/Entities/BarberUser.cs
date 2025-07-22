using CoreService.Domain.Enumerations;

namespace CoreService.Domain.Entities;

public class UserBarber : User
{
    
    public UserBarber(string name, string email, string passwordHash, string phone, UserRules rules = UserRules.User)
        : base(name, email, passwordHash, phone, rules)
    { }

    
    public UserBarber() : base(name:string.Empty, email: string.Empty, passwordHash: string.Empty, phone: string.Empty, rules: UserRules.User)
    { }

    public List<CommissionRule> CommissionRules { get; set; } = [];
}