using CoreService.Application.Common.Interfaces;
using CoreService.Application.Requests;
using CoreService.Application.Responses;
using CoreService.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.Pedidos;

public class GetOrderByBarberHandler : IRequestHandler<GetOrdersByBarberRequest, List<OrderByBarberResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly IUserAccessor _userAccessor;

    public GetOrderByBarberHandler(IApplicationDbContext context, IUserAccessor userAccessor)
    {
        _context = context;
        _userAccessor = userAccessor;
    }

    public async Task<List<OrderByBarberResponse>> Handle(GetOrdersByBarberRequest request, CancellationToken cancellationToken)
    {
        var barbeiroId = _userAccessor.GetUserId();

        return await _context.Set<Order>()
            .Where(p => p.BarberId == barbeiroId)
            .Include(p => p.OrderItems)
            .Select(p => new OrderByBarberResponse
            {
                Id = p.Id,
                ClienteId = p.ClientId,
                Status = p.Status.ToString(),
                TotalValue = p.TotalValue,
                Commission = p.TotalCommission,
                Data = p.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }
}