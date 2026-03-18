using Application.Features.Orders.Command;
using Application.Features.Orders.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.Orders
{
    [Route("api/order")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OrdersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult> Create(CreateOrderCommand command)
        {
            var res = await _mediator.Send(command);
            return ResponseHelper.GenerateResponse(res);
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var res = await _mediator.Send(new GetOrdersQuery());
            return ResponseHelper.GenerateResponse(res);
        }

        [HttpPut("status")]
        public async Task<ActionResult> UpdateStatus(UpdateOrderStatusCommand command)
        {
            var res = await _mediator.Send(command);
            return ResponseHelper.GenerateResponse(res);
        }

    }
}

