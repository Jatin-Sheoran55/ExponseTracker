using Application.Features.Sales.Command;
using Application.Features.Sales.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi;

namespace CleanProject.Controllers.Sales
{
    [Route("api/[controller]")]
    [ApiController]
    public class SaleController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SaleController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSaleCommand command)
        {
            var result = await _mediator.Send(command);
            return ResponseHelper.GenerateResponse(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, decimal discount)
        {
            var result = await _mediator.Send(new UpdateSaleCommand(id, discount));
            return ResponseHelper.GenerateResponse(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllSalesQuery());
            return ResponseHelper.GenerateResponse(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetSaleByIdQuery(id));
            return ResponseHelper.GenerateResponse(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteSaleCommand(id));
            return ResponseHelper.GenerateResponse(result);
        }

        [HttpPost("complete-table/{tableId}")]
        public async Task<IActionResult> CompleteTable(int tableId)
        {
            var result = await _mediator.Send(  new CompleteTableSaleCommand { TableId = tableId });

            return ResponseHelper.GenerateResponse(result);
        }
    }
}

