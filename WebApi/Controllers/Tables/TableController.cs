using Application.Features.Tables.Command;
using Application.Features.Tables.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi;

namespace CleanProject.Controllers.Tables
{
    [Route("api/[controller]")]
    [ApiController]
    public class TableController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TableController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult> CreateTable(CreateTableCommand command)
        {
            var table = await _mediator.Send(command);
            return ResponseHelper.GenerateResponse(table);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DelteTable(int id)
        {
            var result = await _mediator.Send(new DeleteCommand(id));
            return ResponseHelper.GenerateResponse(result);
        }
        [HttpGet]
        public async Task<ActionResult> GetTable()
        {
            var result = await _mediator.Send(new GetAllTableQuery());
            return ResponseHelper.GenerateResponse(result);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult> GetTableById(int id)
        {
            var result = await _mediator.Send(new GetTableByIdQuery(id));
            return ResponseHelper.GenerateResponse(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTable(int id, CreateTableCommand command)
        {
            var result = await _mediator.Send(new UpdateTableCommand(id, command));
            return ResponseHelper.GenerateResponse(result);
        }
    }
}
