

using Application.Common.Mappings.Commons;
using Application.Dto.CommonDtos;
using Domain.Commons.Enums.Sales;
using Domain.Entities.Sales;

namespace Application.Dto.Sales;
public class GetSalePaymentDto : BaseDto,IMapFrom<SalePayment>
{
    public PaymentMethod PaymentMethod { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public decimal Amount { get; set; }
}
