

using Application.Features.Categorys.Command;
using Application.Interfaces.UnitOfWorkRepositories;
using Domain.Entities.Carts;
using Domain.Entities.Categorys;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace Application.Features.Carts.Command;

public class DeleteCartCommand : IRequest<Result<bool>>
{
    public int Id { get; set; }
    public DeleteCartCommand(int id)
    {
        Id = id;
    }
}
internal class DeleteCartCommandHandler : IRequestHandler<DeleteCartCommand, Result<bool>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteCartCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<bool>> Handle(DeleteCartCommand request, CancellationToken cancellationToken)
    {
        var CartExists = await _unitOfWork.Repository<Cart>().Entities
                              .AnyAsync(x => x.Id == request.Id);

        if (!CartExists)
        {
            return Result<bool>.BadRequest("Cart not found.");
        }

        await _unitOfWork.Repository<Cart>().DeleteAsync(request.Id);
        await _unitOfWork.Save(cancellationToken);

        return Result<bool>.Success(true, "Cart deleted successfully.");
    }
}