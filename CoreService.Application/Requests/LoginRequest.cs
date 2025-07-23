using CoreService.Application.Responses;
using MediatR;

namespace CoreService.Application.Requests;

public class LoginRequest : IRequest<LoginResponse>
{
    public string Email { get; set; }
    public string Password { get; set; }
}