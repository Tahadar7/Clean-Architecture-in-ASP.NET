using MediatR;
using MyAPI.Application.Interfaces;
using MyAPI.Domain.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyAPI.Application.Queries
{
     public record GetEmployeeByIdQuery(int id): IRequest<EmployeeDTO?>;
    public class GetEmployeeByIdHandler(IEmployeeRepository employeeRepository) : IRequestHandler<GetEmployeeByIdQuery, EmployeeDTO?>
        {
         public async Task<EmployeeDTO?> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
            {
                return await employeeRepository.GetEmployeeById(request.id);
            }
    }
}
