using Application.Features.Bills.Command;
using Application.Features.Bills.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CleanProject.Controllers.Bills
{
    [Route("api/[controller]")]
    [ApiController]
    public class BillController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BillController(IMediator mediator)
        {
            _mediator = mediator;
        }

        
        [HttpPost]
        public async Task<IActionResult> Create(CreateBillCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
            
        }

       
        [HttpPut]
        public async Task<IActionResult> Update(UpdateBillCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

       
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteBillCommand { Id = id });
            return Ok(result);
        }

      
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetBillByIdQuery { Id = id });
            return Ok(result);
        }

        
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllBillsQuery());
            return Ok(result);
        }
    }

}

