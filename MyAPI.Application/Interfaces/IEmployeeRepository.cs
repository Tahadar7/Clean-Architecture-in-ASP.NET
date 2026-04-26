using MyAPI.Domain.DTO;

namespace MyAPI.Application.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<List<EmployeeDTO>> GetAllEmployees();
        Task<EmployeeDTO?> GetEmployeeById(int id);
        Task<string> AddEmployee(EmployeeDTO employee);
        Task<string> UpdateEmployee(EmployeeDTO employee);
        Task<string> DeleteEmployee(int id);
    }
}
