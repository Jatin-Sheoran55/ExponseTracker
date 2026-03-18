using Application.Features.Expenses.Command;
using Application.Features.Expenses.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.Expenses
{
    [Route("api/expense category")]
    [ApiController]
    public class ExpenseCategoryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ExpenseCategoryController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateExpenseCategoryCommand command)
        {
            var category = await _mediator.Send(command);
            return ResponseHelper.GenerateResponse(category);
        }
      

        [HttpPut("{id}")]
       public async Task<IActionResult> UpdateCategory( int id,CreateExpenseCategoryCommand command)
        {
            var result = await _mediator.Send(new UpdateExpenseCategoryCommand(id, command));
            return ResponseHelper.GenerateResponse(result);
        }

      
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var result = await _mediator.Send(new GetExpenseCategoryByIdQuery(id));
            return ResponseHelper.GenerateResponse(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetCategory()
        {
            var result = await _mediator.Send(new GetAllExpenseCategoryQueries());
            return ResponseHelper.GenerateResponse(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdCategory(int id)
        {
            var result = await _mediator.Send(new GetExpenseCategoryByIdQuery(id));
            return ResponseHelper.GenerateResponse(result);
        }
    }


}

