namespace CoreService.Application.Common.Interfaces;

public interface IUserContextService
{
    string UsuarioId { get; }
    string BarbeiroId { get; }
    string BusinessId { get; }
    string UserRules { get; }
    bool IsAdmin { get; }
}