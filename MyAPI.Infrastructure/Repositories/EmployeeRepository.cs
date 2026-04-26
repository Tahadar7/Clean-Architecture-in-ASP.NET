using Microsoft.EntityFrameworkCore;
using MyAPI.Application.Interfaces;
using MyAPI.Domain.DTO;
using MyAPI.Domain.Entities;
using MyAPI.Infrastructure.Persistency;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyAPI.Infrastructure.Repositories
{
    public class EmployeeRepository(ApplicationDBContext context) : IEmployeeRepository
    {
        public async Task<List<EmployeeDTO>> GetAllEmployees()
        {
            return await context.Employees.Select(e => new EmployeeDTO 
            {
                Id = e.Id,
                Name = e.Name,
                Position = e.Position,
                Email = e.Email,
                PhoneNumber = e.PhoneNumber,
                DateOfBirth = e.DateOfBirth,
                CreatedAt = e.CreatedAt,
                LastUpdatedAt = e.LastUpdatedAt,
                City = e.City
            }).ToListAsync();
        }
        public async Task<EmployeeDTO?> GetEmployeeById(int id)
        {
            return await context.Employees.Select(e => new EmployeeDTO 
            {
                Id = e.Id,
                Name = e.Name,
                Position = e.Position,
                Email = e.Email,
                PhoneNumber = e.PhoneNumber,
                DateOfBirth = e.DateOfBirth,
                CreatedAt = e.CreatedAt,
                LastUpdatedAt = e.LastUpdatedAt,
                City = e.City

            }).FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<string> AddEmployee(EmployeeDTO employee)
        {
            var entity = new Employee
            {
                Name = employee.Name,
                Position = employee.Position,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                DateOfBirth = employee.DateOfBirth,
                CreatedAt = DateTime.UtcNow,
                City = employee.City
            };
            context.Employees.Add(entity);
            await context.SaveChangesAsync();
            return "Employee added successfully";
        }

        public async Task<string> UpdateEmployee(EmployeeDTO employee)
        {
            var existingdata = await context.Employees.FirstOrDefaultAsync(e => e.Id == employee.Id);
            if (existingdata != null)
            {
                existingdata.Name = string.IsNullOrWhiteSpace(employee.Name) ? existingdata.Name : employee.Name;
                existingdata.Position = string.IsNullOrWhiteSpace(employee.Position) ? existingdata.Position : employee.Position;
                existingdata.Email = string.IsNullOrWhiteSpace(employee.Email) ? existingdata.Email : employee.Email;
                existingdata.PhoneNumber = string.IsNullOrWhiteSpace(employee.PhoneNumber) ? existingdata.PhoneNumber : employee.PhoneNumber;
                existingdata.DateOfBirth = employee.DateOfBirth ?? existingdata.DateOfBirth;
                existingdata.LastUpdatedAt = DateTime.UtcNow;
                existingdata.City = string.IsNullOrWhiteSpace(employee.City) ? existingdata.City : employee.City;

                context.Employees.Update(existingdata);
                await context.SaveChangesAsync();
                return "Employee updated successfully";
            }
            return "Employee not found";
        }

        public async Task<string> DeleteEmployee(int id)
        {
            var employee = await context.Employees.FindAsync(id);
            if (employee != null)
            {
                context.Employees.Remove(employee);
                await context.SaveChangesAsync();
                return "Employee deleted successfully";
            }
            return "Employee not found";
        }
    }
}
