using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjectITI.Models;

namespace ProjectITI.Interfaces
{
    internal interface IProjectService
    {
        void AddProject(string name, DateTime startDate, DateTime? endDate);
        void EditProject(int id, string name, DateTime? startDate, DateTime? endDate);
        void DeleteProject(int id);
        void AssignEmployeeToProject(int employeeId, int projectId, string role);
        void RemoveEmployeeFromProject(int employeeId, int projectId);
        IEnumerable<Project> GetAllProjects();
        Project GetProjectById(int id);
        IEnumerable<Employee> GetProjectEmployees(int projectId);
        int GetEmployeeCount(int projectId);
    }
}
