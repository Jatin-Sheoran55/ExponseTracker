

using Application.Interfaces.UnitOfWorkRepositories;
using Domain.Entities.Sales;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace Application.Features.Sales.Command;

public class UpdateSaleCommand : IRequest<Result<Sale>>
{
    public int Id { get; set; }
    public decimal Discount { get; set; }

    public UpdateSaleCommand(int id, decimal discount)
    {
        Id = id;
        Discount = discount;
    }
}
internal class UpdateSaleCommandHandler  : IRequestHandler<UpdateSaleCommand, Result<Sale>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateSaleCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Sale>> Handle(UpdateSaleCommand request, CancellationToken cancellationToken)
    {
        var sale = await _unitOfWork
            .Repository<Sale>()
            .Entities
            .FirstOrDefaultAsync(x => x.Id == request.Id);

        if (sale == null)
            return Result<Sale>.BadRequest("Sale not found");

        sale.Discount = request.Discount;
        sale.NetAmount = sale.Amount - request.Discount;

        await _unitOfWork.Repository<Sale>().UpdateAsync(sale);
        await _unitOfWork.Save(cancellationToken);

        return Result<Sale>.Success(sale, "Sale updated successfully");
    }
}