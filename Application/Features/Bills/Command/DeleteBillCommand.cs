

using Application.Interfaces.UnitOfWorkRepositories;
using Domain.Entities.Bills;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace Application.Features.Bills.Command;

public class DeleteBillCommand : IRequest<Result<bool>>
{
    public int Id { get; set; }
}
internal class DeleteBillCommandHandler : IRequestHandler<DeleteBillCommand, Result<bool>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteBillCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<bool>> Handle(DeleteBillCommand request, CancellationToken cancellationToken)
    {
        var bill = await _unitOfWork.Repository<Bill>()
    .Entities
    .FirstOrDefaultAsync(x => x.Id == request.Id);

        if (bill == null)
            return Result<bool>.BadRequest("Bill Not Found");

        await _unitOfWork.Repository<Bill>().DeleteAsync(bill.Id);
        await _unitOfWork.Save(cancellationToken);

        return Result<bool>.Success(true, "Bill Deleted Successfully");

    }
}

