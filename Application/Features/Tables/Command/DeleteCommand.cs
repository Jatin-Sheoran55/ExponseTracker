
using Application.Interfaces.UnitOfWorkRepositories;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

using Shared;

namespace Application.Features.Tables.Command;

public class DeleteCommand : IRequest<Result<bool>>
{
    public int Id { get; set; }

    public DeleteCommand(int id)
    {
        Id = id;
    }

}
internal class DeleteCommandHandler : IRequestHandler<DeleteCommand, Result<bool>>
{
    private readonly IUnitOfWork _unitofWork;

    public DeleteCommandHandler(IUnitOfWork unitofWork)
    {
        _unitofWork = unitofWork;
    }

    public async Task<Result<bool>> Handle(DeleteCommand request, CancellationToken cancellationToken)
    {
        var table = await _unitofWork.Repository<Table>().Entities
            .AnyAsync(x => x.Id == request.Id);

        if(!table)
        {
            return Result<bool>.BadRequest("Table not found");

        }

        await _unitofWork.Repository<Table>().DeleteAsync(request.Id);
        await _unitofWork.Save(cancellationToken);

        return Result<bool>.Success(true, "Table Deleted Succesfuuly");
    }
} 