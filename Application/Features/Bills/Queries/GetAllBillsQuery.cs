

using Application.Dto.Bills;
using Application.Interfaces.UnitOfWorkRepositories;
using AutoMapper;
using Domain.Entities.Bills;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace Application.Features.Bills.Queries;

public class GetAllBillsQuery : IRequest<Result<List<GetBillDto>>>
{
}
internal class GetAllBillsQueryHandler : IRequestHandler<GetAllBillsQuery, Result<List<GetBillDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllBillsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<List<GetBillDto>>> Handle(GetAllBillsQuery request, CancellationToken cancellationToken)
    {
        var bills = await _unitOfWork.Repository<Bill>()
            .Entities
            .Include(x => x.BillItems)
            .ToListAsync();

        var dto = _mapper.Map<List<GetBillDto>>(bills);

        return Result<List<GetBillDto>>.Success(dto, "Bills Fetched Successfully");

    }
}
