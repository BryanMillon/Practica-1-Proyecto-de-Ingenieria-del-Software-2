using DTO;
using Flurl;
using Flurl.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppLogic
{
    public class EmployeeConnectorFlurl : IEmployeeConnector
    {
        private const string _baseUrl = "https://rh-central.azurewebsites.net";

        public async Task<List<Employee>> RetrieveAllEmployees()
        {
            return await _baseUrl
                .AppendPathSegment("/api/RH/GetAllEmployees")
                .GetJsonAsync<List<Employee>>();
        }

        public Task<Employee> RetrieveEmployeeById(int employeeId)
        {
            throw new NotImplementedException();
        }

        public Task<List<Employee>> RetrieveEmployeesWithLessSeniority()
        {
            throw new NotImplementedException();
        }

        public Task<List<Employee>> RetrieveEmployeesWithLessThanXYears(int years)
        {
            throw new NotImplementedException();
        }

        public Task<List<Employee>> RetrieveEmployeesWithMoreThanXYears(int years)
        {
            throw new NotImplementedException();
        }

        public Task<List<Employee>> RetrieveEmployeesWithMostSeniority()
        {
            throw new NotImplementedException();
        }

        public Task<Employee> RetrieveManagerByEmployeeId(int employeeId)
        {
            throw new NotImplementedException();
        }
    }
}
