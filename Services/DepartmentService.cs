using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ProjectITI.Models;
using ProjectITI.Interfaces;

namespace ProjectITI.Services
{
    internal class DepartmentService : IDepartmentService
    {
        private readonly ApplicationDbContext _context;

        public DepartmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public void AddDepartment(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Department name cannot be empty");
            }

            var department = new Department
            {
                Name = name.Trim()
            };

            _context.Departments.Add(department);
            _context.SaveChanges();
        }

        public void EditDepartment(int id, string name)
        {
            var department = _context.Departments.Find(id);
            if (department == null)
            {
                throw new KeyNotFoundException($"Department with ID {id} not found");
            }

            if (!string.IsNullOrWhiteSpace(name))
            {
                department.Name = name.Trim();
                _context.SaveChanges();
            }
        }

        public void DeleteDepartment(int id)
        {
            var department = _context.Departments
                .Include(d => d.Employees)
                .FirstOrDefault(d => d.DepartmentId == id);

            if (department == null)
            {
                throw new KeyNotFoundException($"Department with ID {id} not found");
            }

            // Check if department has employees
            if (department.Employees.Any())
            {
                throw new InvalidOperationException(
                    $"Cannot delete department {department.Name} because it has assigned employees. " +
                    "Reassign or delete employees first.");
            }

            _context.Departments.Remove(department);
            _context.SaveChanges();
        }

        public IEnumerable<Department> GetAllDepartments()
        {
            return _context.Departments
                .Include(d => d.Employees)
                .ToList();
        }

        
        public Department GetDepartmentById(int id)
        {
            return _context.Departments
                .Include(d => d.Employees)
                .FirstOrDefault(d => d.DepartmentId == id);
        }

        public int GetEmployeeCount(int departmentId)
        {
            return _context.Departments
                .Where(d => d.DepartmentId == departmentId)
                .SelectMany(d => d.Employees)
                .Count();
        }
    }
}
