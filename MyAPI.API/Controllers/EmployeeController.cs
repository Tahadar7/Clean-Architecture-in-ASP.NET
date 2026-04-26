using MediatR;
using Microsoft.AspNetCore.Mvc;
using MyAPI.Application.Commands.EmployeeCommands;
using MyAPI.Application.Queries;
using MyAPI.Application.Queries.EmployeeQueries;
using MyAPI.Domain.DTO;

namespace MyAPI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController(IMediator mediator) : ControllerBase
    {
        [HttpGet("employees")]
        public async Task<IActionResult> AllEmployees()
        {
            var result = await mediator.Send(new GetAllEmployeesQuery());
            return Ok(result);
        }

        [HttpGet("search/{id}")]
                public async Task<IActionResult> GetEmployee([FromRoute] int id)
        {
            var result = await mediator.Send(new GetEmployeeByIdQuery(id));
            if (result == null)
                return NotFound($"Employee with ID {id} not found.");
            return Ok(result);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateEmployee([FromBody] EmployeeDTO employeeDTO)
        {
            var result = await mediator.Send(new AddEmployeeCommand(employeeDTO));
            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteEmployee([FromRoute] int id)
        {
            var result = await mediator.Send(new DeleteEmployeeCommand(id));
            return Ok(result);
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateEmployee([FromBody] EmployeeDTO employeeDTO)
        {
            var result = await mediator.Send(new UpdateEmployeeCommand(employeeDTO));
            return Ok(result);
        }
    }
}
