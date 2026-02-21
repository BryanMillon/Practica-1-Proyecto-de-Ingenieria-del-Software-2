using DTO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;


namespace AppLogic
{
    public interface IEmployeeConnector

    {
        Task<List<Employee>> RetrieveAllEmployees();
        Task<Employee> RetrieveManagerByEmployeeId(int employeeId);
        Task<List<Employee>> RetrieveEmployeesWithMostSeniority();

        Task<List<Employee>> RetrieveEmployeesWithLessSeniority();

        Task<Employee> RetrieveEmployeeById(int employeeId);
        Task<List<Employee>> RetrieveEmployeesWithMoreThanXYears(int years);

        Task<List<Employee>> RetrieveEmployeesWithLessThanXYears(int years);
    }

    public class EmployeeConnector : IEmployeeConnector
    {
        private static HttpClient _httpClient;
        private const string _baseUrl = "https://rh-central.azurewebsites.net/";

        public EmployeeConnector()
        {
            if (_httpClient is null)
            {
                _httpClient = new HttpClient()
                {
                    BaseAddress = new Uri(_baseUrl),
                    Timeout = TimeSpan.FromSeconds(15)
                };
            }
        }


        //FUNCION PARA TRAER TODOS LOS EMPLEADOS
        public async Task<List<Employee>> RetrieveAllEmployees()
        {
            string serviceUrl = "/api/RH/GetAllEmployees";
            string result = await InvokeGetAsync(serviceUrl);
            var dtoEmployees = JsonConvert.DeserializeObject<List<Employee>>(result);

            return dtoEmployees;
        }

        //FUNCION PARA BUSCAR LA INFORMACION DEL MANAGER EN BASE AL ID DEL EMPLEADO
        public async Task<Employee?> RetrieveManagerByEmployeeId(int employeeId)
        {
            var employees = await RetrieveAllEmployees();
            var employee = employees.FirstOrDefault(e => e.Id == employeeId);

            if (employee is null || employee.ManagerId is null)
                return null;

            return employees.FirstOrDefault(e => e.Id == employee.ManagerId);
        }

        //FUNCION PARA BUSCAR EL EMPLEADO O LOS EMPLEADOS CON MAS AÑOS EN LA COMPAÑIA

        public async Task<List<Employee>> RetrieveEmployeesWithMostSeniority()
        {
            var employees = await RetrieveAllEmployees();

            var oldestHiringDate = employees.Min(e => e.HiringDate);

            return employees.Where(e => e.HiringDate == oldestHiringDate).ToList();
        }

        //FUNCION PARA BUSCAR EL EMPLEADO O LOS EMPLEADOS CON MENOS AÑOS EN LA COMPAÑIA


        public async Task<List<Employee>> RetrieveEmployeesWithLessSeniority()
        {
            var employees = await RetrieveAllEmployees();

            var newestHiringDate = employees.Max(e => e.HiringDate);

            return employees.Where(e => e.HiringDate == newestHiringDate).ToList();
        }

        //FUNCION PARA BUSCAR EL EMPLEADO POR EL ID

        public async Task<Employee?> RetrieveEmployeeById(int employeeId)
        {
            var employees = await RetrieveAllEmployees();
            var employee = employees.FirstOrDefault(e => e.Id == employeeId);
            return employee;
        }


        //FUNCION PARA BUSCAR LOS EMPLEADOS, QUE TIENEN IGUAL O MAS AÑOS EN LA COMPAÑIA


        public async Task<List<Employee>> RetrieveEmployeesWithMoreThanXYears(int years)
        {
            var employees = await RetrieveAllEmployees();
            return employees.Where(e => e.HiringDate.Year >= years).ToList();
        }

        //FUNCION PARA BUSCAR LOS EMPLEADOS, QUE TIENEN IGUAL O MENOS AÑOS EN LA COMPAÑIA


        public async Task<List<Employee>> RetrieveEmployeesWithLessThanXYears(int years)
        {
            var employees = await RetrieveAllEmployees();
            return employees.Where(e => e.HiringDate.Year <= years).ToList();
        }

        #region Metodos Helpers
        private async Task<string> InvokeGetAsync(string uri)
        {
            try
            {
                string responseString = string.Empty;
                var results = await _httpClient.GetAsync(uri);
                if (results.IsSuccessStatusCode)
                {
                    responseString = await results.Content.ReadAsStringAsync();
                }

                return responseString;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        private async Task<string> InvokePutAsync(string uri, StringContent content)
        {
            try
            {
                string responseString = string.Empty;
                var results = await _httpClient.PutAsync(uri, content);
                if (results.IsSuccessStatusCode)
                {
                    responseString = await results.Content.ReadAsStringAsync();
                }

                return responseString;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        private async Task<string> InvokePostAsync(string uri, StringContent content)
        {
            try
            {
                string responseString = string.Empty;
                var results = await _httpClient.PostAsync(uri, content);
                if (results.IsSuccessStatusCode)
                {
                    responseString = await results.Content.ReadAsStringAsync();
                }

                return responseString;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        #endregion Metodos Helpers
    }
}






