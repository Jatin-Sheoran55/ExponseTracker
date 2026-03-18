
using Application.Common.Mappings.Commons;
using Application.Dto.CommonDtos;
using Domain.Entities.Orders;

namespace Application.Dto.Orders;

public class GetOrderDto : BaseDto , IMapFrom<Order>
{
    public int TableNo { get; set; }
    public string? Note { get; set; }

    public List<GetOrderItemDto> Items { get; set; }
}
