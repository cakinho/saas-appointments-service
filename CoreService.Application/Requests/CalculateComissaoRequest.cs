using CoreService.Application.Queries.Commission.DTOS;
using MediatR;

namespace CoreService.Application.Requests;

public record CalculateComissaoRequest(string PedidoId) : IRequest<CommissionsDto>;