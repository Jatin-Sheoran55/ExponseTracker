

using Application.Common.Mappings.Commons;
using Application.Dto.Bills;
using Application.Interfaces.UnitOfWorkRepositories;
using Domain.Entities.BillItems;
using Domain.Entities.Bills;
using MediatR;
using Shared;

namespace Application.Features.Bills.Command;

public class CreateBillCommand : IRequest<Result<int>>, ICreateMapFrom<Bill>
{
    public GetBillDto Bill { get; set; }
}
internal class CreateBillCommandHandler : IRequestHandler<CreateBillCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateBillCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(CreateBillCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Bill;

        var bill = new Bill
        {
            UserId = dto.UserId,
            TableId = dto.TableId.Value,
            Note = dto.Note,
            Status = dto.Status,
            IsPaid = dto.IsPaid
        };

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

        await _unitOfWork.Repository<Bill>().AddAsync(bill);
        await _unitOfWork.Save(cancellationToken);

        return Result<int>.Success(bill.Id, "Bill Created Successfully");
    }
}