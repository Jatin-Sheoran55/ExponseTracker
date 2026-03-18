

using System.ComponentModel.DataAnnotations;
using Application.Interfaces.Repositories.Organization;
using Application.Interfaces.UnitOfWorkRepositories;
using AutoMapper;
using Domain.Entities.Users.UserAddresses;
using Domain.Entities.Users.UserProfiles;
using Domain.Entities.Users;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Shared;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Users.Command;

public class UpdateUserCommand : IRequest<Result<string>>
{
    [Required(ErrorMessage = "Id is required")]
    public string Id { get; set; }

    [StringLength(50, ErrorMessage = "FirstName cannot exceed 50 characters")]
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
}
internal class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Result<string>>
{
    private readonly UserManager<User> _userManager;
    private readonly IMapper _mapper;
    private readonly IOrganizationRepository _organizationRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateUserCommandHandler(UserManager<User> userManager, IMapper mapper, IOrganizationRepository organizationRepository, IUnitOfWork unitOfWork)
    {
        _userManager = userManager;
        _mapper = mapper;
        _organizationRepository = organizationRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<string>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.Id);
        if (user == null)
        {
            return Result<string>.NotFound("User not found.");
        }

        // Update user information - only update non-null fields
        if (request.FirstName != null)
            user.FirstName = request.FirstName;
        if (request.LastName != null)
            user.LastName = request.LastName;
       

        var updateUserResult = await _userManager.UpdateAsync(user);
        if (!updateUserResult.Succeeded)
        {
            var errors = string.Join(", ", updateUserResult.Errors.Select(e => e.Description));
            return Result<string>.BadRequest($"Failed to update user: {errors}");
        }

        // Update UserProfile if any profile fields are provided
      

      
        return Result<string>.Success(user.Id, "User updated successfully.");
    }

   

 
    private async Task UpdateUserProfile(UpdateUserCommand request, string userId, CancellationToken cancellationToken)
    {
        var userProfileExists = await _unitOfWork.Repository<UserProfile>()
            .Entities
            .AnyAsync(up => up.UserId == userId, cancellationToken);

        UserProfile userProfile;
        if (!userProfileExists)
        {
            // Create new profile if it doesn't exist
            userProfile = new UserProfile
            {
                UserId = userId
            };
            await _unitOfWork.Repository<UserProfile>().AddAsync(userProfile);
            await _unitOfWork.Save(cancellationToken);
        }
        else
        {
            userProfile = await _unitOfWork.Repository<UserProfile>()
                .Entities
                .FirstOrDefaultAsync(up => up.UserId == userId, cancellationToken);
        }

      

   

      
    }
}