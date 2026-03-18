
using Application.Common.Mappings.Commons;
using Application.Interfaces.Services;
using Application.Interfaces.UnitOfWorkRepositories;
using AutoMapper;
using Domain.Entities.Categorys;
using MediatR;
using Microsoft.AspNetCore.Http;
using Shared;

namespace Application.Features.Categorys.Command;

public class CreateCategoryCommand : IRequest<Result<string>>,ICreateMapFrom<Category>
{
    public string Name { get; set; }
    public IFormFile Profile { get; set; }
    public string Description { get; set; }
}
internal class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, Result<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFileService _fileService;
    private readonly IMapper _mapper;

    public CreateCategoryCommandHandler(IMapper mapper, IFileService fileService, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _fileService = fileService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<string>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var imageUrl = await _fileService.UploadAsync(request.Profile, "Category");

       

        var Category = _mapper.Map<Category>(request);
        
        Category.Profile = imageUrl;

        await _unitOfWork.Repository<Category>().AddAsync(Category);
        await _unitOfWork.Save(cancellationToken);

        return Result<string>.Success("Category created successfully.");
    }
}