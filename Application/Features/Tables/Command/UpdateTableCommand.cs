
using Application.Interfaces.UnitOfWorkRepositories;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace Application.Features.Tables.Command;

public class UpdateTableCommand : IRequest<Result<Table>>
{
    public int Id { get; set; }
  
    public CreateTableCommand CreateCommand { get; set; } = new();

    public UpdateTableCommand(int id, CreateTableCommand createCommand)
    {
        Id = id;
        CreateCommand = createCommand;
    }
}
internal class UpdateTableCommandHandler : IRequestHandler<UpdateTableCommand, Result<Table>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public UpdateTableCommandHandler(IUnitOfWork unitOfWork,IMapper _mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = _mapper;
    }
    public async Task<Result<Table>> Handle(UpdateTableCommand request, CancellationToken cancellationToken)
    {
        var table = await _unitOfWork.Repository<Table>().Entities.FirstOrDefaultAsync(x => x.Id == request.Id);

        if (table == null)
        {
            return Result<Table>.BadRequest("Sorry id not found");
        }

        _mapper.Map(request.CreateCommand, table);

        await _unitOfWork.Repository<Table>().UpdateAsync(table);
        await _unitOfWork.Save(cancellationToken);

        return Result<Table>.Success("Update Table...");

    }
}