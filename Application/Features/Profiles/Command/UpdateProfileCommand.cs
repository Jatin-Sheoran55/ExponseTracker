
using Application.Features.Categorys.Command;
using Application.Interfaces.Services;
using Application.Interfaces.UnitOfWorkRepositories;
using Domain.Entities.Categorys;
using Domain.Entities.Profiles;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace Application.Features.Profiles.Command;

public class UpdateProfileCommand : IRequest<Result<Profile>>
{
    public int Id { get; set; }

    public CreateProfileCommand CreateCommand { get; set; } = new();

    public  UpdateProfileCommand(int id, CreateProfileCommand createCommand)
    {
        Id = id; 
        CreateCommand = createCommand;
    }
}
public record GetProfileDto(IFormFile File);

internal class UpdateProfileCommandHandler : IRequestHandler<UpdateProfileCommand, Result<Profile>>
{
    private readonly AutoMapper.IMapper _mapper;
    private readonly IFileService _fileService;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProfileCommandHandler(AutoMapper.IMapper mapper, IFileService fileService, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _fileService = fileService;
        _unitOfWork = unitOfWork;
    }
    public async Task<Result<Profile>> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
    {
        if (request.CreateCommand == null || request.CreateCommand.ImageUrl.Length == 0)
            return Result<Profile>.BadRequest("Image is required.");

        var category = await _unitOfWork.Repository<Profile>().Entities.FirstOrDefaultAsync(x => x.Id == request.Id);

        if (category == null)
        {
            return Result<Profile>.BadRequest("Sorry id not found");
            category.ImageUrl = await _fileService.UploadAsync(request.CreateCommand.ImageUrl, "documents");
        }

        _mapper.Map(request.CreateCommand, category);

        await _unitOfWork.Repository<Profile>().UpdateAsync(category);
        await _unitOfWork.Save(cancellationToken);

        return Result<Profile>.Success("Update Category...");
    }
}
