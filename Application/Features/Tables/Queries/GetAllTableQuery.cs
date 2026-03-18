

using Application.Dto.Tables;
using Application.Interfaces.UnitOfWorkRepositories;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Shared;

namespace Application.Features.Tables.Queries;

public class GetAllTableQuery : IRequest<Result<List<GetTableDto>>>
{
}
internal class GetAllTableQueryHandler : IRequestHandler<GetAllTableQuery, Result<List<GetTableDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetAllTableQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Result<List<GetTableDto>>> Handle(GetAllTableQuery request, CancellationToken cancellationToken)
    {
        var tables = await _unitOfWork.Repository<Table>().GetAll();
        var map = _mapper.Map<List<GetTableDto>>(tables);
        return Result<List<GetTableDto>>.Success(map, "Table List");
    }
}