using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeLibrary.Models;

namespace EmployeeLibrary.Repos
{
    public interface IEmployeeRepository
    {
        Task NewEmployeeAsync(Employee employee);
        Task<Employee> GetEmployeeAsync(int eid);
        Task<List<Employee>> GetAllEmployeesAsync();
        Task UpdateEmployeeAsync(int eid, Employee employee);
        Task DeleteEmployeeAsync(int eid);


    }
}
