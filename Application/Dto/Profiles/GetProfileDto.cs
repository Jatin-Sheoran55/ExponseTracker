

using Application.Common.Mappings.Commons;
using Application.Dto.CommonDtos;
using AutoMapper;

namespace Application.Dto.Profiles;

public class GetProfileDto : BaseDto, IMapFrom<Profile>
{
    public string IMageUrl { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }

    public string? UserId { get; set; }
}
