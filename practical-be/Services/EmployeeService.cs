using practical_be.DTOs;
using practical_be.Models;
using practical_be.Repositories.Interface;
using practical_be.Services.Interface;

namespace practical_be.Services
{
    public class EmployeeService: IEmployeeService
    {
        private readonly IEmployeeRepository _repo;

        public EmployeeService(IEmployeeRepository repo)
        {
            _repo = repo;
        }

        public async Task<Employee> Create(EmployeeDto dto)
        {
            var emp = new Employee
            {
                Name = dto.Name,
                Age = dto.Age,
                Email = dto.Email,
                MobileNumber = dto.MobileNumber,
                CreatedAt = DateTime.Now
            };
            await _repo.Add(emp);
            return emp;
        }

        public async Task Delete(int id)
        {
            await _repo.Delete(id);
        }

        public async Task<List<Employee>> GetAll()
        {
            return await _repo.GetAll();
        }

        public async Task<Employee> Update(int id, EmployeeDto dto)
        {
            var emp = await _repo.GetById(id);
            emp.Name = dto.Name;
            emp.Age = dto.Age;
            emp.Email = dto.Email;
            emp.MobileNumber = dto.MobileNumber;
            emp.ModifiedAt = DateTime.Now;
            await _repo.Update(emp);
            return emp;
        }
    }
}
