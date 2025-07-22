
using CoreService.Domain.Common;

namespace CoreService.Domain.Entities;

public class Client : BaseEntity
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
}