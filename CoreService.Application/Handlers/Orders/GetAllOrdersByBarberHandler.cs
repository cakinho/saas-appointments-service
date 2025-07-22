using System.Security.Claims;
using CoreService.Application.Common.Interfaces;
using CoreService.Application.Queries.Orders.Dtos;
using CoreService.Application.Queries.Orders.Requests;
using CoreService.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.Pedidos;

public class GetAllOrdersByBarberHandler : IRequestHandler<GetAllOrdersByBarberQuery, List<OrderResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public GetAllOrdersByBarberHandler(IApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<List<OrderResponse>> Handle(GetAllOrdersByBarberQuery request, CancellationToken cancellationToken)
    {
        var userId = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            throw new UnauthorizedAccessException("Usuário não autenticado.");

        var orders = await _context.Set<Order>()
            .Where(p => p.BarberId == userId)
            .Include(p => p.OrderItems)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);

        var clients = await _context.Set<Domain.Entities.Client>()
            .Where(c => orders.Select(p => p.ClientId).Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, c => c.Name, cancellationToken);

        return orders.Select(p => new OrderResponse
        {
            Id = p.Id,
            ClienteNome = clients.ContainsKey(p.ClientId) ? clients[p.ClientId] : "Desconhecido",
            Data = p.CreatedAt,
            ValorTotal = p.TotalValue,
            Status = p.Status.ToString()
        }).ToList();
    }
}