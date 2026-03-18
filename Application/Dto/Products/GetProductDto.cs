

using Application.Common.Mappings.Commons;
using Application.Dto.CommonDtos;
using Domain.Entities.Products;

namespace Application.Dto.Products;

public class GetProductDto : BaseDto,IMapFrom<Product>
{
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public string Profile { get; set; }
    public int? CategoryId { get; set; }
}
