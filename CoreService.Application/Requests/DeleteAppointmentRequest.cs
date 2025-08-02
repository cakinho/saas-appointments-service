using MediatR;

namespace CoreService.Application.Requests;

public class DeleteAppointmentRequest : IRequest
{
    public string Id { get; set; } = string.Empty;
}