using Application.Features.Carts.Command;
using Application.Features.Carts.Queries;
using Application.Features.Categorys.Command;
using Application.Features.Categorys.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.Carts
{
    [Route("api/cart")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CartController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateCart([FromForm] CreateCartCommand command)
        {
            var result = await _mediator.Send(command);
            return ResponseHelper.GenerateResponse(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCart(int id, [FromForm] CreateCartCommand command)
        {
            var result = await _mediator.Send(new UpdateCartCommand(id, command));
            return ResponseHelper.GenerateResponse(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetCart([FromQuery] GetAllCartQuery query)
        {
            var Carts = await _mediator.Send(query);
            return Ok(Carts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCartById(int id)
        {
            var result = await _mediator.Send(new GetCartByIdQuery(id));
            return ResponseHelper.GenerateResponse(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCart(int id)
        {
            var result = await _mediator.Send(new DeleteCartCommand(id));
            return ResponseHelper.GenerateResponse(result);
        }
    }
}

