

using Application.Interfaces.UnitOfWorkRepositories;
using Domain.Entities.Sales;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace Application.Features.Sales.Queries;

public class GetAllSalesQuery : IRequest<Result<List<Sale>>>
{

}
internal class GetAllSaleQueryHandler  : IRequestHandler<GetAllSalesQuery, Result<List<Sale>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllSaleQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<Sale>>> Handle(GetAllSalesQuery request, CancellationToken cancellationToken)
    {
        var sales = await _unitOfWork
            .Repository<Sale>()
            .Entities
            .Include(x => x.SaleProducts)
            .Include(x => x.SalePayments)
            .ToListAsync();

        return Result<List<Sale>>.Success(sales, "Sale list");
    }
}