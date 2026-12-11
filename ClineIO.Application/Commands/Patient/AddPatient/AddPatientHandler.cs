using ClineIO.Application.Models;
using ClineIO.Core.Repositories;
using MediatR;

namespace ClineIO.Application.Commands.Patient.AddPatient;

public class AddPatientHandler : IRequestHandler<AddPatientCommand, Result>
{
    private readonly IPatientRepository _repository;
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    public AddPatientHandler(IPatientRepository repository, IUserRepository userRepository, IRoleRepository roleRepository)
    {
        _repository = repository;
        _userRepository = userRepository;
        _roleRepository = roleRepository;
    }

    public async Task<Result> Handle(AddPatientCommand request, CancellationToken cancellationToken)
    {
        if (await _userRepository.EmailExists(request.Email))
            return Result.Failure("Email já cadastrado");

        var role = await _roleRepository.GetByName(nameof(Core.Entities.Patient));
        if (role is null)
            return Result.Failure("Perfil 'Patient' não encontrado na tabela Roles");

        var entity = request.ToEntity(role);
        await _repository.Add(entity);
        return Result.Success;
    }
}
