

using Application.Common.Mappings.Commons;
using Application.Features.Categorys.Command;
using Application.Interfaces.Services;
using Application.Interfaces.UnitOfWorkRepositories;
using AutoMapper;
using Domain.Entities.Carts;
using Domain.Entities.Categorys;
using Domain.Entities.Products;
using MediatR;
using Microsoft.AspNetCore.Http;
using Shared;

namespace Application.Features.Carts.Command;

public class CreateCartCommand : IRequest<Result<string>>,ICreateMapFrom<Cart>
{
    public int Quantity     { get; set; }
   
    public int? ProductId { get; set; }

    public int? TableId { get; set; }
}
internal class CreateCartCommandHandler : IRequestHandler<CreateCartCommand, Result<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFileService _fileService;
    private readonly IMapper _mapper;

    public CreateCartCommandHandler(IMapper mapper, IFileService fileService, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _fileService = fileService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<string>> Handle(CreateCartCommand request, CancellationToken cancellationToken)
    {
        if (request.ProductId.HasValue)
        {
            var productExists = await _unitOfWork.Repository<Product>()
                                                 .GetByID(request.ProductId.Value);

            if (productExists == null)
            {
                return Result<string>.BadRequest("Product Id is not exist.");
            }
        }

        var cart = _mapper.Map<Cart>(request);

        await _unitOfWork.Repository<Cart>().AddAsync(cart);
        await _unitOfWork.Save(cancellationToken);

        return Result<string>.Success("Cart created successfully.");
    }
}