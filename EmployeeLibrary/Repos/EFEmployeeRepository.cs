using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLibrary.Repos
{
    public class EFEmployeeRepository:IEmployeeRepository
    {
        ZelisEmployeeDBContext ctx = new ZelisEmployeeDBContext();

        public async Task DeleteEmployeeAsync(int eid)
        {
            Employee emp2del = await GetEmployeeAsync(eid);
            try
            {
                ctx.Employees.Remove(emp2del);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new EmployeeException(ex.Message);

            }
        }

        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            List<Employee> employees = await ctx.Employees.ToListAsync();
            return employees;
        }

        public async Task<Employee> GetEmployeeAsync(int eid)
        {
            try
            {
                Employee employee = await (from e in ctx.Employees where e.EmpId == eid select e).FirstAsync();
                return employee;
            }
            catch
            {
                throw new EmployeeException("no such employee found");
            }
        }

        public async Task NewEmployeeAsync(Employee employee)
        {
            try
            {
                await ctx.Employees.AddAsync(employee);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new EmployeeException(ex.Message);
            }
        }

        public async Task UpdateEmployeeAsync(int eid, Employee employee)
        {
            Employee emp2edit = await GetEmployeeAsync(eid);
            emp2edit.EmpName = employee.EmpName;
            emp2edit.Email = employee.Email;
            emp2edit.Phone = employee.Phone;
            emp2edit.Designation = employee.Designation;
            try
            {
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new EmployeeException(ex.Message);
            }
        }
    }

}

