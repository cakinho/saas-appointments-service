using MediatR;

namespace CoreService.Application.Requests;

public class CompleteOrder : IRequest
{
    public string OrderId { get; set; }   
}