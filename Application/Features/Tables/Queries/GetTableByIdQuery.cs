
using Application.Dto.Tables;
using Application.Interfaces.UnitOfWorkRepositories;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Shared;

namespace Application.Features.Tables.Queries;

public class GetTableByIdQuery : IRequest<Result<GetTableDto>>
{
    public int Id { get; set; }
    public GetTableByIdQuery(int id)
    {
        Id = id;
    }
}
internal class GetTableByIdQueryHandler : IRequestHandler<GetTableByIdQuery, Result<GetTableDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetTableByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Result<GetTableDto>> Handle(GetTableByIdQuery request, CancellationToken cancellationToken)
    {
        var table = await _unitOfWork.Repository<Table>().GetByID(request.Id);
        if (table == null)
            return Result<GetTableDto>.BadRequest("Sorry id not found");
        var map = _mapper.Map<GetTableDto>(table);
        return Result<GetTableDto>.Success(map, "Table");
    }
}