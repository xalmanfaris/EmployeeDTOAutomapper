using Microsoft.AspNetCore.Mvc;
using YourProject.Data;
using YourProject.DTOs;
using AutoMapper;

namespace YourProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public EmployeesController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetEmployees()
        {
            var employees = _context.Employees.ToList();
            var result = _mapper.Map<List<EmployeeDto>>(employees);
            return Ok(result);
        }
    }
}
