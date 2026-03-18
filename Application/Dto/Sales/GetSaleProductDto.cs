
using Application.Common.Mappings.Commons;
using Application.Dto.CommonDtos;
using Domain.Entities.Sales;

namespace Application.Dto.Sales;

public class GetSaleProductDto : BaseDto,IMapFrom<SaleProduct>
{
    public int? ProductId { get; set; }
    public int Quantity { get; set; }
}
