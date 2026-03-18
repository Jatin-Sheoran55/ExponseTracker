

using Application.Features.Categorys.Command;
using Application.Interfaces.Services;
using Application.Interfaces.UnitOfWorkRepositories;
using AutoMapper;
using Domain.Entities.Carts;
using Domain.Entities.Categorys;
using Domain.Entities.Products;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace Application.Features.Carts.Command;

public class UpdateCartCommand : IRequest<Result<Cart>>
{
    public int Id { get; set; }
    public CreateCartCommand CreateCommand { get; set; } = new();

    public UpdateCartCommand(int id, CreateCartCommand createCommand)
    {
        Id = id;
        CreateCommand = createCommand;
    }
}
internal class UpdateCartCommandHandler : IRequestHandler<UpdateCartCommand, Result<Cart>>
{
    private readonly IMapper _mapper;
    private readonly IFileService _fileService;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCartCommandHandler(IMapper mapper, IUnitOfWork CategoriRepository, IFileService fileService)
    {
        _mapper = mapper;
        _fileService = fileService;
        _unitOfWork = CategoriRepository;
    }

    public async Task<Result<Cart>> Handle(UpdateCartCommand request, CancellationToken cancellationToken)
    {
        if (request.CreateCommand.ProductId.HasValue)
        {
            var product = await _unitOfWork.Repository<Product>()
                                           .GetByID(request.CreateCommand.ProductId.Value);

            if (product == null)
            {
                return Result<Cart>.BadRequest("Product Id is not exist.");
            }
        }

        var cart = await _unitOfWork.Repository<Cart>()
                                    .Entities
                                    .FirstOrDefaultAsync(x => x.Id == request.Id);

        if (cart == null)
        {
            return Result<Cart>.BadRequest("Sorry id not found");
        }

        _mapper.Map(request.CreateCommand, cart);

        await _unitOfWork.Repository<Cart>().UpdateAsync(cart);
        await _unitOfWork.Save(cancellationToken);

        return Result<Cart>.Success("Update Cart...");
    }
}