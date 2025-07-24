using CoreService.Domain.Enumerations;

namespace CoreService.Application.Common.Interfaces;

public interface IUserContextService
{
    string UsuarioId { get; }
    string BarbeiroId { get; }
    string BusinessId { get; }
    UserRules UserRules { get; }
    bool IsAdmin { get; }
}