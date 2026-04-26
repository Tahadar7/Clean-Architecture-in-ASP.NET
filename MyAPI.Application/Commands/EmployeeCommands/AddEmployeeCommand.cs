using MediatR;
using MyAPI.Application.Interfaces;
using MyAPI.Domain.DTO;

namespace MyAPI.Application.Commands.EmployeeCommands
{
    public record AddEmployeeCommand(EmployeeDTO Employee) : IRequest<string>;
    public class AddEmployeeHandler(IEmployeeRepository employeeRepository) : IRequestHandler<AddEmployeeCommand, string>
    {
        public async Task<string> Handle(AddEmployeeCommand request, CancellationToken cancellationToken)
        {
            return await employeeRepository.AddEmployee(request.Employee);
        }
    }

}
