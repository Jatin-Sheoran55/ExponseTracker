using Application.Features.Categorys.Command;
using Application.Features.Profiles.Command;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi;

namespace CleanProject.Controllers.Profiles
{
    [Route("api/profile")]
    [ApiController]
    public class ProfileController : ControllerBase
    {

        private readonly IMediator _mediator;

        public ProfileController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult> CreateProfile(CreateProfileCommand command)
        {
            var about = await _mediator.Send(command);
            return ResponseHelper.GenerateResponse(about);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProfile(int id, CreateProfileCommand command)
        {
            var result = await _mediator.Send(new UpdateProfileCommand(id, command));
            return ResponseHelper.GenerateResponse(result);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProfile(int id)
        {
            var about = await _mediator.Send(new DeleteProfileCommand(id));
            return ResponseHelper.GenerateResponse(about);
        }

    }
}
