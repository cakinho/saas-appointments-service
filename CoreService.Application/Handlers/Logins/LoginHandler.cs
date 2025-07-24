using CoreService.Application.Common.Interfaces;
using CoreService.Application.Requests;
using CoreService.Application.Responses;
using CoreService.Domain.Interfaces;
using MediatR;

namespace CoreService.Application.Handlers;

public class LoginHandler : IRequestHandler<LoginRequest, LoginResponse>
{

    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IHashService _hashService;

    public LoginHandler(IUserRepository userRepository, IJwtTokenService jwtTokenService, IHashService hashService)
    {
        _userRepository = userRepository;
        _jwtTokenService = jwtTokenService;
        _hashService = hashService;
    }

    public async Task<LoginResponse> Handle(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.ObterPorEmailAsync(request.Email);

        if (user == null)
            throw new UnauthorizedAccessException("Usuário ou senha inválidos.");

        if (!_hashService.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Credenciais inválidas.");

        var token = _jwtTokenService.GenerateToken(user.Id, user.Name, user.Rules, user.BusinessId);

        return new LoginResponse
        {
            Token = token,
            UsuarioId = user.Id,
            Nome = user.Name,
            Perfil = user.Rules.ToString()
        };
    }
}
