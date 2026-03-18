

using Application.Dto.Bills;
using Application.Interfaces.UnitOfWorkRepositories;
using AutoMapper;
using Domain.Entities.Bills;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace Application.Features.Bills.Queries;

public class GetBillByIdQuery : IRequest<Result<GetBillDto>>
{
    public int Id { get; set; }
}
internal class GetBillByIdQueryHandler
    : IRequestHandler<GetBillByIdQuery, Result<GetBillDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetBillByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<GetBillDto>> Handle(GetBillByIdQuery request, CancellationToken cancellationToken)
    {
        var bill = await _unitOfWork.Repository<Bill>()
            .Entities
            .Include(x => x.BillItems)
            .FirstOrDefaultAsync(x => x.Id == request.Id);

        if (bill == null)
            return Result<GetBillDto>.BadRequest("Bill Not Found");

        var dto = _mapper.Map<GetBillDto>(bill);

        return Result<GetBillDto>.Success(dto, "Bill Found");

    }
}


