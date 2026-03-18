

using Application.Common.Mappings.Commons;
using Application.Interfaces.UnitOfWorkRepositories;
using AutoMapper;
using Domain.Entities;
using MediatR;

using Shared;

namespace Application.Features.Tables.Command;

public class CreateTableCommand : IRequest<Result<string>>, ICreateMapFrom<Table>
{
    public int TableNumber { get; set; }
}
internal class CreateTableCommandHandler : IRequestHandler<CreateTableCommand, Result<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateTableCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<string>> Handle(CreateTableCommand request, CancellationToken cancellationToken)
    {
        var table = _mapper.Map<Table>(request);

        await _unitOfWork.Repository<Table>().AddAsync(table);
        await _unitOfWork.Save(cancellationToken);

        return Result<string>.Success("Table Created Successfully");
    }
}
