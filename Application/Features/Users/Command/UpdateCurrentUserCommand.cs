

using System.ComponentModel.DataAnnotations;
using Application.Interfaces.Repositories.UserIdAndOrganizationIds;
using Application.Interfaces.UnitOfWorkRepositories;
using AutoMapper;
using Domain.Entities.Users.UserAddresses;
using Domain.Entities.Users.UserProfiles;
using Domain.Entities.Users;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Shared;

namespace Application.Features.Users.Command;

public class UpdateCurrentUserCommand : IRequest<Result<string>>
{
    [StringLength(50, ErrorMessage = "FirstName cannot exceed 50 characters")]
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
}
internal class UpdateCurrentUserCommandHandler : IRequestHandler<UpdateCurrentUserCommand, Result<string>>
{
    private readonly UserManager<User> _userManager;
    private readonly IMapper _mapper;
    private readonly IUserIdAndOrganizationIdRepository _userOrganization;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCurrentUserCommandHandler(UserManager<User> userManager, IMapper mapper, IUserIdAndOrganizationIdRepository userOrganization, IUnitOfWork unitOfWork)
    {
        _userManager = userManager;
        _mapper = mapper;
        _userOrganization = userOrganization;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<string>> Handle(UpdateCurrentUserCommand request, CancellationToken cancellationToken)
    {
        var useOrga = await _userOrganization.Get();

        var user = await _userManager.FindByIdAsync(useOrga.UserId);
        if (user == null)
        {
            return Result<string>.NotFound("User not found.");
        }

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

      

        return Result<string>.Success(user.Id, "User updated successfully.");
    }   

   
      
     
    }

