

using Application.Dto.Bills;
using Application.Interfaces.UnitOfWorkRepositories;
using Domain.Entities.BillItems;
using Domain.Entities.Bills;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace Application.Features.Bills.Command;

public class UpdateBillCommand : IRequest<Result<bool>>
{
    public GetBillDto Bill { get; set; }
}
internal class UpdateBillCommandHandler : IRequestHandler<UpdateBillCommand, Result<bool>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateBillCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<bool>> Handle(UpdateBillCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Bill;

        var bill = await _unitOfWork.Repository<Bill>()
            .Entities
            .Include(x => x.BillItems)
            .FirstOrDefaultAsync(x => x.Id == dto.Id);

        if (bill == null)
            return Result<bool>.BadRequest("Bill Not Found");

        bill.UserId = dto.UserId;
        bill.TableId = dto.TableId.Value;
        bill.Note = dto.Note;
        bill.Status = dto.Status;
        bill.IsPaid = dto.IsPaid;

        
        bill.BillItems.Clear();

        foreach (var item in dto.Items)
        {
            bill.BillItems.Add(new BillItem
            {
                ProductId = item.ProductId.Value,
                Price = item.Price,
                Quantity = item.Quantity
            });
        }

        bill.TotalAmount = bill.BillItems.Sum(x => x.Total);

        await _unitOfWork.Save(cancellationToken);

        return Result<bool>.Success(true, "Bill Updated Successfully");
    }
}
