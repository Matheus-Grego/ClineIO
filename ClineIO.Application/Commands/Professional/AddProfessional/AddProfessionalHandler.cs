using ClineIO.Application.Models;
using ClineIO.Core.Repositories;
using ClineIO.Infrastructure.Auth;
using MediatR;

namespace ClineIO.Application.Commands.Professional.AddProfessional;

public class AddProfessionalHandler : IRequestHandler<AddProfessionalCommand, Result>
{
    private readonly IProfessionalRepository _repository;
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    public AddProfessionalHandler(IProfessionalRepository repository, IUserRepository userRepository, IRoleRepository roleRepository)
    {
        _repository = repository;
        _userRepository = userRepository;
        _roleRepository = roleRepository;
    }
    public async Task<Result> Handle(AddProfessionalCommand request, CancellationToken cancellationToken)
    {
        if (await _userRepository.EmailExists(request.Email))
            return Result.Failure("Email já cadastrado");

        var role = await _roleRepository.GetByName(nameof(Core.Entities.Professional));
        if (role is null)
            return Result.Failure("Perfil 'Professional' não encontrado na tabela Roles");

        request.Password = PasswordHash.HashPassword(request.Password);
        var entity = request.ToEntity(role);
        await _repository.Add(entity);
        return Result.Success;
    }
}
