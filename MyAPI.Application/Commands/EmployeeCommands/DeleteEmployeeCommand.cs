using MediatR;
using MyAPI.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyAPI.Application.Commands.EmployeeCommands
{
    public record DeleteEmployeeCommand(int Id) : IRequest<string>;

    public class DeleteEmployeeHandler(IEmployeeRepository employeeRepository) : IRequestHandler<DeleteEmployeeCommand, string>
    {
        public async Task<string> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
        {
            return await employeeRepository.DeleteEmployee(request.Id);
        }
    }

}
