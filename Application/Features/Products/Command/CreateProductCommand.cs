

using Application.Common.Mappings.Commons;
using Application.Interfaces.Services;
using Application.Interfaces.UnitOfWorkRepositories;
using AutoMapper;
using Domain.Entities.Categorys;
using Domain.Entities.Products;
using MediatR;
using Microsoft.AspNetCore.Http;
using Shared;

namespace Application.Features.Products.Command;

public class CreateProductCommand : IRequest<Result<string>>,ICreateMapFrom<Product>
{
    public string Name { get; set; }
    public string Description { get; set; }
    public IFormFile Profile { get; set; }
    public decimal Price { get; set; }
    public int? CategoryId { get; set; }

}
internal class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Result<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFileService _fileService;
    private readonly IMapper _mapper;

    public CreateProductCommandHandler(IMapper mapper, IFileService fileService, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _fileService = fileService;
        _unitOfWork = unitOfWork;
    }
    public async Task<Result<string>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        if (request.CategoryId.HasValue)
        {
            var categoryExists = await _unitOfWork.Repository<Category>().GetByID(request.CategoryId.Value);
            if (categoryExists == null)
            {
                return Result<string>.BadRequest("Category id not exit");
            }
        }

        var imageUrl = await _fileService.UploadAsync(request.Profile, "Product");

        var product = _mapper.Map<Product>(request);

        product.Profile = imageUrl;

        await _unitOfWork.Repository<Product>().AddAsync(product);
        await _unitOfWork.Save(cancellationToken);

        return Result<string>.Success("Product Created Successfully");

    }
}