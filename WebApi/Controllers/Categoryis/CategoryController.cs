using Application.Features.Categorys.Command;
using Application.Features.Categorys.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.Categoryis
{
    [Route("api/category")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CategoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult> CreateCategory(CreateCategoryCommand command)
        {
            var about = await _mediator.Send(command);
            return ResponseHelper.GenerateResponse(about);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCateory(int id, CreateCategoryCommand command)
        {
            var result = await _mediator.Send(new UpdateCategoryCommand(id, command));
            return ResponseHelper.GenerateResponse(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetCategory()
        {
            var about = await _mediator.Send(new GetAllCategoryQuery());
            return ResponseHelper.GenerateResponse(about);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetCategoryById(int id)
        {
            var about = await _mediator.Send(new GetCategoryByIdQuery(id));
            return ResponseHelper.GenerateResponse(about);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var about = await _mediator.Send(new DeleteCategoryCommand(id));
            return ResponseHelper.GenerateResponse(about);
        }
    }
}
    