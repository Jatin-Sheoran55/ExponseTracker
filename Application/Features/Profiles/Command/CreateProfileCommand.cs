


using Application.Common.Mappings.Commons;
using Application.Features.Categorys.Command;
using Application.Interfaces.Services;
using Application.Interfaces.UnitOfWorkRepositories;

using Domain.Entities.Profiles;
using Domain.Entities.Users;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shared;


namespace Application.Features.Profiles.Command;

public class CreateProfileCommand : IRequest<Result<string>>, ICreateMapFrom<Profile>
{
    public string FirstName { get; set; }
    public IFormFile ImageUrl { get; set; }
    public string Email { get; set; }
    public string? UserId { get; set; }
}
internal class CreateProfileCommandHandler : IRequestHandler<CreateProfileCommand, Result<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFileService _fileService;
    private readonly AutoMapper.IMapper _mapper;
    private readonly UserManager<User> _userManager;

    public CreateProfileCommandHandler(AutoMapper.IMapper mapper, IFileService fileService, IUnitOfWork unitOfWork, UserManager<User> userManager)
    {
        _mapper = mapper;
        _fileService = fileService;
        _unitOfWork = unitOfWork;
        _userManager = userManager;
    }

    public async Task<Result<string>> Handle(CreateProfileCommand request, CancellationToken cancellationToken)
    {
        if (request.ImageUrl == null || request.ImageUrl.Length == 0)
            return Result<string>.BadRequest("Image is required.");

        if (!string.IsNullOrWhiteSpace(request.UserId))
        {
            var userExists = await _userManager.Users
                .AnyAsync(x => x.Id == request.UserId);

            if (!userExists)
                return Result<string>.BadRequest("User does not exist.");
        }

        var imageUrl = await _fileService.UploadAsync(request.ImageUrl, "Profiles");

        var profile = _mapper.Map<Profile>(request);
        profile.ImageUrl = imageUrl;

        await _unitOfWork.Repository<Profile>().AddAsync(profile);
        await _unitOfWork.Save(cancellationToken);

        return Result<string>.Success("Created successfully.");
    }
}