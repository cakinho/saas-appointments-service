using MediatR;

namespace CoreService.Application.Requests;

public record UpdateBarberRequest(string Id, string Email, string Telefone, string? NovaSenha) : IRequest;