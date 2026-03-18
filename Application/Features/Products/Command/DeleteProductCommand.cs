

using Application.Features.Categorys.Command;
using Application.Interfaces.UnitOfWorkRepositories;
using Domain.Entities.Categorys;
using Domain.Entities.Products;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace Application.Features.Products.Command;

public class DeleteProductCommand : IRequest<Result<bool>>
{
    public int Id { get; set; }
    public DeleteProductCommand(int id)
    {
        Id = id;
    }
}
internal class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, Result<bool>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProductCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<bool>> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var ProductExists = await _unitOfWork.Repository<Product>().Entities
                              .AnyAsync(x => x.Id == request.Id);

        if (!ProductExists)
        {
            return Result<bool>.BadRequest("product not found.");
        }

        await _unitOfWork.Repository<Category>().DeleteAsync(request.Id);
        await _unitOfWork.Save(cancellationToken);

        return Result<bool>.Success(true, "Product deleted successfully.");
    }
}