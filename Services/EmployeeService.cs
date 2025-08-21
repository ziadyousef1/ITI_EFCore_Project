using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ProjectITI.Models;
using ProjectITI.Interfaces;

namespace ProjectITI.Services
{
    internal class EmployeeService : IEmployeeService
    {
        private readonly ApplicationDbContext _context;

        public EmployeeService(ApplicationDbContext context)
        {
            _context = context;
        }

        public void AddEmployee(string firstName, string lastName, int? departmentId = null)
        {
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                throw new ArgumentException("First name and last name cannot be empty");
            }

            var employee = new Employee
            {
                FirstName = firstName.Trim(),
                LastName = lastName.Trim(),
                DepartmentId = departmentId
            };

            _context.Employees.Add(employee);
            _context.SaveChanges();
        }

        public void EditEmployee(int id, string firstName, string lastName)
        {
            var employee = _context.Employees.Find(id);
            if (employee == null)
            {
                throw new KeyNotFoundException($"Employee with ID {id} not found");
            }

            if (!string.IsNullOrWhiteSpace(firstName))
            {
                employee.FirstName = firstName.Trim();
            }

            if (!string.IsNullOrWhiteSpace(lastName))
            {
                employee.LastName = lastName.Trim();
            }

            _context.SaveChanges();
        }

        public void DeleteEmployee(int id)
        {
            var employee = _context.Employees
                .Include(e => e.EmployeeProjects)
                .FirstOrDefault(e => e.EmployeeId == id);

            if (employee == null)
            {
                throw new KeyNotFoundException($"Employee with ID {id} not found");
            }

            
            _context.EmployeeProjects.RemoveRange(employee.EmployeeProjects);
            _context.Employees.Remove(employee);
            _context.SaveChanges();
        }

        public void AssignToDepartment(int employeeId, int departmentId)
        {
            var employee = _context.Employees.Find(employeeId);
            if (employee == null)
            {
                throw new KeyNotFoundException($"Employee with ID {employeeId} not found");
            }

            var department = _context.Departments.Find(departmentId);
            if (department == null)
            {
                throw new KeyNotFoundException($"Department with ID {departmentId} not found");
            }

            employee.DepartmentId = departmentId;
            _context.SaveChanges();
        }

        public IEnumerable<Employee> GetAllEmployees()
        {
            return _context.Employees
                .Include(e => e.Department)
                .Include(e => e.EmployeeProjects)
                    .ThenInclude(ep => ep.Project)
                .ToList();
        }


        public Employee GetEmployeeById(int id)
        {
            return _context.Employees
                .Include(e => e.Department)
                .Include(e => e.EmployeeProjects)
                .ThenInclude(ep => ep.Project)
                .FirstOrDefault(e => e.EmployeeId == id);
        }

        public IEnumerable<Employee> GetEmployeesByDepartment(int departmentId)
        {
            return _context.Employees
                .Where(e => e.DepartmentId == departmentId)
                .ToList();
        }
    }
}
