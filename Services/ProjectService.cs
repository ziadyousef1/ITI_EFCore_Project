using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ProjectITI.Models;
using ProjectITI.Interfaces;

namespace ProjectITI.Services
{
    internal class ProjectService : IProjectService
    {
        private readonly ApplicationDbContext _context;

        public ProjectService(ApplicationDbContext context)
        {
            _context = context;
        }

        public void AddProject(string name, DateTime startDate, DateTime? endDate)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Project name cannot be empty");
            }

            if (endDate.HasValue && startDate >= endDate.Value)
            {
                throw new ArgumentException("End date must be after start date");
            }

            var project = new Project
            {
                Name = name.Trim(),
                StartDate = startDate,
                EndDate = endDate
            };

            _context.Projects.Add(project);
            _context.SaveChanges();
        }

        public void EditProject(int id, string name, DateTime? startDate, DateTime? endDate)
        {
            var project = _context.Projects.Find(id);
            if (project == null)
            {
                throw new KeyNotFoundException($"Project with ID {id} not found");
            }

            if (!string.IsNullOrWhiteSpace(name))
            {
                project.Name = name.Trim();
            }

            if (startDate.HasValue && !endDate.HasValue)
            {
                if (project.EndDate.HasValue && startDate.Value >= project.EndDate.Value)
                {
                    throw new ArgumentException("Start date must be before existing end date");
                }
                project.StartDate = startDate.Value;
            }

            
            else if (!startDate.HasValue && endDate.HasValue)
            {
                if (project.StartDate >= endDate.Value)
                {
                    throw new ArgumentException("End date must be after existing start date");
                }
                project.EndDate = endDate.Value;
            }

            
            else if (startDate.HasValue && endDate.HasValue)
            {
                if (startDate.Value >= endDate.Value)
                {
                    throw new ArgumentException("End date must be after start date");
                }
                project.StartDate = startDate.Value;
                project.EndDate = endDate.Value;
            }


            _context.SaveChanges();
        }

        public void DeleteProject(int id)
        {
            var project = _context.Projects
                .Include(p => p.EmployeeProjects)
                .FirstOrDefault(p => p.ProjectId == id);

            if (project == null)
            {
                throw new KeyNotFoundException($"Project with ID {id} not found");
            }

            
            _context.EmployeeProjects.RemoveRange(project.EmployeeProjects);

            
            _context.Projects.Remove(project);
            _context.SaveChanges();
        }

        public void AssignEmployeeToProject(int employeeId, int projectId, string role)
        {

            var employee = _context.Employees.Find(employeeId);
            if (employee == null)
                throw new KeyNotFoundException($"Employee with ID {employeeId} not found");

            var project = _context.Projects.Find(projectId);
            if (project == null)
                throw new KeyNotFoundException($"Project with ID {projectId} not found");

            var existingAssignment = _context.EmployeeProjects
                .FirstOrDefault(ep => ep.EmployeeId == employeeId && ep.ProjectId == projectId);

            if (existingAssignment != null)
                throw new InvalidOperationException($"Employee {employeeId} is already assigned to project {projectId}");

            var employeeProject = new EmployeeProject
            {
                EmployeeId = employeeId,
                ProjectId = projectId,
                Role = role
            };

            _context.EmployeeProjects.Add(employeeProject);
            _context.SaveChanges();
        }

        public void RemoveEmployeeFromProject(int employeeId, int projectId)
        {
            var assignment = _context.EmployeeProjects
                .FirstOrDefault(ep => ep.EmployeeId == employeeId && ep.ProjectId == projectId);

            if (assignment == null)
            {
                throw new KeyNotFoundException(
                    $"Employee {employeeId} is not assigned to project {projectId}");
            }

            _context.EmployeeProjects.Remove(assignment);
            _context.SaveChanges();
        }

        public IEnumerable<Project> GetAllProjects()
        {
            return _context.Projects
                .Include(p => p.EmployeeProjects)
                .ThenInclude(ep => ep.Employee)
                .ToList();
        }

        
        public Project GetProjectById(int id)
        {
            return _context.Projects
                .Include(p => p.EmployeeProjects)
                .ThenInclude(ep => ep.Employee)
                .FirstOrDefault(p => p.ProjectId == id);
        }

        public IEnumerable<Employee> GetProjectEmployees(int projectId)
        {
            return _context.EmployeeProjects
                .Where(ep => ep.ProjectId == projectId)
                .Select(ep => ep.Employee)
                .ToList();
        }

        public int GetEmployeeCount(int projectId)
        {
            return _context.EmployeeProjects
                .Count(ep => ep.ProjectId == projectId);
        }
    }
}
