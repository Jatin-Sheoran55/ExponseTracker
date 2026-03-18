
using Application.Features.Categorys.Command;
using Application.Interfaces.Services;
using Application.Interfaces.UnitOfWorkRepositories;
using AutoMapper;
using Domain.Entities.Categorys;
using Domain.Entities.Products;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace Application.Features.Products.Command;

public class UpdateProductCommand : IRequest<Result<Product>>
{
    public int Id { get; set; }
    public CreateProductCommand CreateCommand { get; set; } = new();

    public UpdateProductCommand(int id, CreateProductCommand createCommand)
    {
        Id = id;
        CreateCommand = createCommand;
    }
}
public record GetProductDto(IFormFile File);

internal class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Result<Product>>
{
    private readonly IMapper _mapper;
    private readonly IFileService _fileService;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProductCommandHandler(IMapper mapper, IUnitOfWork CategoriRepository, IFileService fileService)
    {
        _mapper = mapper;
        _fileService = fileService;
        _unitOfWork = CategoriRepository;
    }

    public async Task<Result<Product>> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        if (request.CreateCommand.CategoryId.HasValue)
        {
            var category = await _unitOfWork.Repository<Product>().GetByID(request.CreateCommand.CategoryId.Value);

            if (category == null)
            {
                return Result<Product>.BadRequest("Category  Id is not exist.");
            }
        }
        if (request.CreateCommand == null || request.CreateCommand.Profile.Length == 0)
            return Result<Product>.BadRequest("Image is required.");

        var product = await _unitOfWork.Repository<Product>().Entities.FirstOrDefaultAsync(x => x.Id == request.Id);

        if (product == null)
        {
            return Result<Product>.BadRequest("Sorry id not found");
            product.Profile = await _fileService.UploadAsync(request.CreateCommand.Profile, "documents");
        }

        _mapper.Map(request.CreateCommand, product);

        await _unitOfWork.Repository<Product>().UpdateAsync(product);
        await _unitOfWork.Save(cancellationToken);

        return Result<Product>.Success("Update Product...");
    }
}
