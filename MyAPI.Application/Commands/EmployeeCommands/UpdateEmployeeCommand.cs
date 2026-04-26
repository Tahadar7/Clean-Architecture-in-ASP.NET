using MediatR;
using MyAPI.Application.Interfaces;
using MyAPI.Domain.DTO;

namespace MyAPI.Application.Commands.EmployeeCommands
{
    public record UpdateEmployeeCommand(EmployeeDTO Employee) : IRequest<string>;
    public class UpdateEmployeeHandler(IEmployeeRepository employeeRepository) : IRequestHandler<UpdateEmployeeCommand, string>
    {
        public async Task<string> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
        {
            return await employeeRepository.UpdateEmployee(request.Employee);
        }
    }
}
