
using Application.Common.Mappings.Commons;
using Application.Dto.BillItems;
using Application.Dto.CommonDtos;
using Domain.Commons.Enums.Bills;
using Domain.Entities.Bills;

namespace Application.Dto.Bills;

public class GetBillDto : BaseDto,IMapFrom<Bill>
{
    public string? UserId { get; set; }
    public int? TableId { get; set; }

    public decimal TotalAmount { get; set; }

    public string? Note { get; set; }

    public BillStatus Status { get; set; }

    public bool IsPaid { get; set; }

    public List<BillItemDto> Items { get; set; }
}
