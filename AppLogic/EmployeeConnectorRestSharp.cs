using DTO;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppLogic
{
    public class EmployeeConnectorRestSharp : IEmployeeConnector
    {
        private const string _baseUrl = "https://rh-central.azurewebsites.net";

        public async Task<List<Employee>> RetrieveAllEmployees()
        {
            var client = new RestClient(_baseUrl);
            var request = new RestRequest("/api/RH/GetAllEmployees", Method.Get);
            var response = await client.ExecuteAsync<List<Employee>>(request);
            return response.Data;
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
