

using Application.Interfaces.UnitOfWorkRepositories;
using Domain.Entities.Sales;
using MediatR;
using Shared;

namespace Application.Features.Sales.Command;

public class CompleteTableSaleCommand : IRequest<Result<string>>
{
    public int? TableId { get; set; }
}
internal class CompleteTableSaleCommandHandler : IRequestHandler<CompleteTableSaleCommand, Result<string>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CompleteTableSaleCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<string>> Handle(  CompleteTableSaleCommand request,  CancellationToken cancellationToken)
    {
        var sales = await _unitOfWork
            .Repository<Sale>() .GetAll();

    
        var lastSale = sales
            .Where(x => x.TableId == request.TableId && !x.IsCompleted)
            .OrderByDescending(x => x.Id) .FirstOrDefault();

        if (lastSale == null)
            return Result<string>.BadRequest("No pending sale found for this table.");

        
        lastSale.IsCompleted = true;

        await _unitOfWork.Save(cancellationToken);

        return Result<string>.Success("Table sale completed successfully.");
    }
}