using practical_be.DTOs;
using practical_be.Models;

namespace practical_be.Services.Interface
{
    public interface IEmployeeService
    {
        Task<List<Employee>> GetAll();
        Task<Employee> Create(EmployeeDto dto);
        Task<Employee> Update(int id, EmployeeDto dto);
        Task Delete(int id);
    }
}
