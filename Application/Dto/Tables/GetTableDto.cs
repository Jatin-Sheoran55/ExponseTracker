
using Application.Common.Mappings.Commons;
using Application.Dto.CommonDtos;
using Domain.Entities;


namespace Application.Dto.Tables;

public class GetTableDto : BaseDto, IMapFrom<Table>
{
    public int TableNumber { get; set; }
}
