using ClineIO.Application.Models;
using ClineIO.Core.Repositories;
using ClineIO.Infrastructure.Auth;
using MediatR;

namespace ClineIO.Application.Commands.Auth.Login;

public class LoginHandler : IRequestHandler<LoginCommand, Result<LoginViewModel>>
{
    private const string InvalidCredentials = "Email ou senha inválidos";

    private readonly IUserRepository _userRepository;
    private readonly IAuthService _authService;

    public LoginHandler(IUserRepository userRepository, IAuthService authService)
    {
        _userRepository = userRepository;
        _authService = authService;
    }

    public async Task<Result<LoginViewModel>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            return Result<LoginViewModel>.Failure(InvalidCredentials);

        var user = await _userRepository.GetByEmail(request.Email);

        if (user is null || !PasswordHash.ComparePassword(request.Password, user.PasswordHash))
            return Result<LoginViewModel>.Failure(InvalidCredentials);

        var role = user.Role!.Name;
        var (token, expiresAt) = _authService.GenerateToken(user.Id, user.Email, role);
        return Result<LoginViewModel>.Success(new LoginViewModel(token, expiresAt, user.Id, user.Email, role));
    }
}
