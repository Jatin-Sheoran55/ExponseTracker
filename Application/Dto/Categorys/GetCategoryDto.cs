

using Application.Common.Mappings.Commons;
using Application.Dto.CommonDtos;
using Domain.Entities.Categorys;

namespace Application.Dto.Categorys;

public class GetCategoryDto : BaseDto,IMapFrom<Category>
{
    public string Name { get; set; }
    public string Profile { get; set; }
    public string Description { get; set; }
}
