using ClineIO.Application.Models;
using ClineIO.Core.Repositories;
using MediatR;

namespace ClineIO.Application.Commands.Professional.UpdateProfessional;

public class UpdateProfessionalHandler : IRequestHandler<UpdateProfessionalCommand, Result>
{
    private readonly IProfessionalRepository _repository;
    private readonly IUserRepository _userRepository;
    public UpdateProfessionalHandler(IProfessionalRepository repository, IUserRepository userRepository)
    {
        _repository = repository;
        _userRepository = userRepository;
    }

    public async Task<Result> Handle(UpdateProfessionalCommand request, CancellationToken cancellationToken)
    {
        var result = await _repository.GetById(request.Id);
        if (result == null)
        {
            return Result.Failure("Professional not found");
        }
        if (await _userRepository.EmailExists(request.Email, result.Id))
            return Result.Failure("Email já cadastrado");
        var person = request.ToEntity();
        result.UpdateUser(person);
        await _repository.Update(result);
        
        return Result.Success;
    }
}