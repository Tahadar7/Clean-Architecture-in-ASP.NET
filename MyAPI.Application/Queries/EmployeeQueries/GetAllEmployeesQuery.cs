using MediatR;
using MyAPI.Application.Interfaces;
using MyAPI.Domain.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyAPI.Application.Queries.EmployeeQueries
{
   public record GetAllEmployeesQuery() : IRequest<List<EmployeeDTO>>;
    public class GetAllEmployeesHandler(IEmployeeRepository employeeRepository) : IRequestHandler<GetAllEmployeesQuery, List<EmployeeDTO>>
    {
        public async Task<List<EmployeeDTO>> Handle(GetAllEmployeesQuery request, CancellationToken cancellationToken)
        {
            return await employeeRepository.GetAllEmployees();
        }
    }
}
