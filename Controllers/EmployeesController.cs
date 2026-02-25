using EmployeeAdminPortal.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EmployeeAdminPortal.Models;
using EmployeeAdminPortal.Models.Entities; 

namespace EmployeeAdminPortal.Controllers
{   //localhost:xxx/api/employees
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        public EmployeesController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }


        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            var allemployess=dbContext.Employees.ToList();
            return Ok(allemployess);
        }


        [HttpGet]
        [Route("{id:guid}")]
        public IActionResult GetEmployeesById(Guid id)
        {
            var employee = dbContext.Employees.Find(id);
            if (employee == null)
            {
                return NotFound();
            }
            return Ok(employee);
        }

        [HttpPost]
        public IActionResult AddEmployee(AddEmployeeDto addEmployeeDto)
        {


            var employeeEntity = new Employee()
            {
                Name = addEmployeeDto.Name,
                Email = addEmployeeDto.Email,
                Phone = addEmployeeDto.Phone,
                Salary = addEmployeeDto.Salary,
            };
            dbContext.Employees.Add(employeeEntity);
            dbContext.SaveChanges();

            return Ok(employeeEntity);
        }

        [HttpPut]
        public IActionResult UpdateEmployee(Guid id, UpdateEmployeeDto updateEmployeeDto)
        {
            var employeeEntity = dbContext.Employees.Find(id);
            if (employeeEntity == null)
            {
                return NotFound();
            }
            employeeEntity.Name = updateEmployeeDto.Name;
            employeeEntity.Email = updateEmployeeDto.Email;
            employeeEntity.Phone = updateEmployeeDto.Phone;
            employeeEntity.Salary = updateEmployeeDto.Salary;
            dbContext.SaveChanges();
            return Ok(employeeEntity);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public IActionResult DeleteEmployee(Guid id)
        {
            var employeeEntity = dbContext.Employees.Find(id);
            if (employeeEntity == null)
            {
                return NotFound();
            }

            dbContext.Employees.Remove(employeeEntity);
            dbContext.SaveChanges();
            return Ok();
        }
    }


}
