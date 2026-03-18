

using Application.Common.Mappings.Commons;
using Application.Dto.CommonDtos;
using Domain.Entities.Sales;

namespace Application.Dto.Sales;

public class GetSaleDto : BaseDto,IMapFrom<Sale>
{
    public int? TableId { get; set; }
    public string? UserId { get; set; }

    public decimal Amount { get; set; }
    public decimal Discount { get; set; }
    public decimal NetAmount { get; set; }

    public List<GetSaleProductDto> Products { get; set; }
    public List<GetSalePaymentDto> Payments { get; set; }
}
