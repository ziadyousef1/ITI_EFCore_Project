
using Microsoft.EntityFrameworkCore;
using ProjectITI.Models;
using ProjectITI.Services;
using ProjectITI.UI;

namespace ProjectITI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            using (var dbContext = new ApplicationDbContext())
            {
                var employeeService = new EmployeeService(dbContext);
                var departmentService = new DepartmentService(dbContext);
                var projectService = new ProjectService(dbContext);

                var menu = new MainMenu(employeeService, departmentService, projectService);
                menu.Run();
            }
        }
    }
}