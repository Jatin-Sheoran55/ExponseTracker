

using Application.Interfaces.UnitOfWorkRepositories;
using Domain.Entities.Sales;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace Application.Features.Sales.Queries;

public class GetSaleByIdQuery : IRequest<Result<Sale>>
{
    public int Id { get; set; }

    public GetSaleByIdQuery(int id)
    {
        Id = id;
    }
}
internal class GetSaleByIdQueryHandler
    : IRequestHandler<GetSaleByIdQuery, Result<Sale>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetSaleByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Sale>> Handle(GetSaleByIdQuery request, CancellationToken cancellationToken)
    {
        var sale = await _unitOfWork
            .Repository<Sale>()
            .Entities
            .Include(x => x.SaleProducts)
            .Include(x => x.SalePayments)
            .FirstOrDefaultAsync(x => x.Id == request.Id);

        if (sale == null)
            return Result<Sale>.BadRequest("Sale not found");

        return Result<Sale>.Success(sale, "Sale details");
    }
}