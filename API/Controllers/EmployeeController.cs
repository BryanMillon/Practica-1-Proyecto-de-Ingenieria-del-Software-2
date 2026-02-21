using AppLogic;
using DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RestSharp;
using Flurl.Http;


namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {

        private readonly IEmployeeConnector _employeeConnector;

        public EmployeeController(IEmployeeConnector employeeConnector)
        {
            _employeeConnector = employeeConnector;
        }

        [HttpGet("GetAllEmployees")]
        public async Task<List<Employee>> GetAllEmployees()
        {
            return await _employeeConnector.RetrieveAllEmployees();
        }


        [HttpGet("GetEmployeeManager")]
        public async Task<IActionResult> GetEmployeeManager(int pEmployeeId)
        {
            var manager = await _employeeConnector.RetrieveManagerByEmployeeId(pEmployeeId);

            if (manager is null)
                return NotFound($"No se encontró manager para el empleado con ID {pEmployeeId}");

            return Ok(manager);
        }

        [HttpGet("GetOldestEmployee")]
        public async Task<List<Employee>> GetOldestEmployee()
        {
            return await _employeeConnector.RetrieveEmployeesWithMostSeniority();
        }

        [HttpGet("GetNewestEmployee")]
        public async Task<List<Employee>> GetNewestEmployee()
        {
            return await _employeeConnector.RetrieveEmployeesWithLessSeniority();
        }

        [HttpGet("GetEmployeeById")]
        public async Task<IActionResult> GetEmployeeById(int pEmployeeId)
        {
            var employee = await _employeeConnector.RetrieveEmployeeById(pEmployeeId);

            if (employee is null)
                return NotFound($"No se encontró el empleado con ID {pEmployeeId}");

            return Ok(employee);
        }

        [HttpGet("GetEmployeesWithMoreThan")]
        public async Task<List<Employee>> GetEmployeesWithMoreThan(int pYear)
        {
            return await _employeeConnector.RetrieveEmployeesWithMoreThanXYears(pYear);
        }

        [HttpGet("GetEmployeesWithLessThan")]
        public async Task<List<Employee>> GetEmployeesWithLessThan(int pYear)
        {
            return await _employeeConnector.RetrieveEmployeesWithLessThanXYears(pYear);
        }

        //METODO GetAllEmployees CON RESTSHARP
        [HttpGet("GetAllEmployeesRestSharp")]
        public async Task<IActionResult> GetAllEmployeesRestSharp()
        {
            var connector = new EmployeeConnectorRestSharp();
            var employees = await connector.RetrieveAllEmployees();
            return Ok(employees);
        }



        //METODO GetAllEmployees CON FLURL
        [HttpGet("GetAllEmployeesFlur")]
        public async Task<IActionResult> GetAllEmployeesFlur()
        {
            var connector = new EmployeeConnectorFlurl();
            var employees = await connector.RetrieveAllEmployees();
            return Ok(employees);
        }
    }
}

