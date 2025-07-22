using MediatR;

namespace CoreService.Application.Requests;

public class CancelOrderRequest : IRequest
{
    public string OrderId { get; set; }
}