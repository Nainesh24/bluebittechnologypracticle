using Microsoft.AspNetCore.Mvc;
using practical_be.DTOs;
using practical_be.Services.Interface;

namespace practical_be.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;

        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.GetAll());
        }
        [HttpPost]
        public async Task<IActionResult> Create(EmployeeDto dto)
        {
            return Ok(await _service.Create(dto));
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, EmployeeDto dto)
        {
            return Ok(await _service.Update(id, dto));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.Delete(id);
            return Ok();
        }
    }
}
