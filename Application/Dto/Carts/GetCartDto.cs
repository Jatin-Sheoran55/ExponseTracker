

using Application.Common.Mappings.Commons;
using Application.Dto.CommonDtos;
using Domain.Entities.Carts;

namespace Application.Dto.Carts;

public class GetCartDto : BaseDto,IMapFrom<Cart>
{
    public int Quantity { get; set; }
    
    public int? ProductId {  get; set; }

    public int? TableId { get; set; }
}
