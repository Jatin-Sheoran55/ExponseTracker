
using Application.Interfaces.UnitOfWorkRepositories;
using Domain.Entities.Categorys;
using Domain.Entities.Profiles;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace Application.Features.Profiles.Command;

public class DeleteProfileCommand : IRequest<Result<bool>>
{
    public int Id { get; set; }
    public DeleteProfileCommand(int id)
    {
        Id = id;
    }
}
internal class DeleteProfileCommandHandler : IRequestHandler<DeleteProfileCommand, Result<bool>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProfileCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<bool>> Handle(DeleteProfileCommand request, CancellationToken cancellationToken)
    {
        var CategoriExists = await _unitOfWork.Repository<Profile>().Entities
            .AnyAsync(x => x.Id == request.Id);

        if (!CategoriExists)
        {
            return Result<bool>.BadRequest("Profile not found.");
        }

        await _unitOfWork.Repository<Profile>().DeleteAsync(request.Id);
        await _unitOfWork.Save(cancellationToken);

        return Result<bool>.Success(true, "Profile deleted successfully.");
    }
}