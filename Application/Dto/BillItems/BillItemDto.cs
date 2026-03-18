

using Application.Common.Mappings.Commons;
using Application.Dto.CommonDtos;
using Domain.Entities.BillItems;

namespace Application.Dto.BillItems;

public class BillItemDto : BaseDto,IMapFrom<BillItem>
{

    public int? ProductId { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public decimal Total { get; set; }
}
