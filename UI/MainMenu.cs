using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ProjectITI.Interfaces;
using ProjectITI.Models;

namespace ProjectITI.UI
{
    internal class MainMenu
    {
        private readonly List<MenuItem> _menuItems;
        private readonly IEmployeeService _employeeService;
        private readonly IDepartmentService _departmentService;
        private readonly IProjectService _projectService;
        private int _selectedIndex = 0;

        public MainMenu(IEmployeeService employeeService,
                       IDepartmentService departmentService,
                       IProjectService projectService)
        {
            _employeeService = employeeService;
            _departmentService = departmentService;
            _projectService = projectService;

            _menuItems = new List<MenuItem>
            {
                new("1", "Add Employee", AddEmployee, ConsoleColor.Green),
                new("2", "Add Department", AddDepartment, ConsoleColor.Green),
                new("3", "Add Project", AddProject, ConsoleColor.Green),
                new("4", "Edit Employee Data", EditEmployee, ConsoleColor.Yellow),
                new("5", "Assign Employee To Department", AssignEmployeeToDepartment, ConsoleColor.Yellow),
                new("6", "Assign Employee to Project", AssignEmployeeToProject, ConsoleColor.Yellow),
                new("7", "Remove Employee from Project", RemoveEmployeeFromProject, ConsoleColor.Yellow),
                new("8", "Edit Department Data", EditDepartmentData, ConsoleColor.Yellow),
                new("9", "Edit Project Data", EditProjectData, ConsoleColor.Yellow),
                new("10", "Delete Employee", DeleteEmployee, ConsoleColor.Red),
                new("11", "Delete Department", DeleteDepartment, ConsoleColor.Red),
                new("12", "Delete Project", DeleteProject, ConsoleColor.Red),
                new("13", "Display Employees", DisplayEmployees, ConsoleColor.Cyan),
                new("14", "Display Departments", DisplayDepartments, ConsoleColor.Cyan),
                new("15", "Display Projects", DisplayProjects, ConsoleColor.Cyan),
                new("16", "Exit", Exit, ConsoleColor.Magenta)
            };
        }

        

        private void AddEmployee()
        {
            Console.Clear();
            PrintHeader("ADD EMPLOYEE");
            
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Enter First Name: ");
            Console.ResetColor();
            string firstName = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Enter Last Name: ");
            Console.ResetColor();
            string lastName = Console.ReadLine();
            
            // Show available departments
            var departments = _departmentService.GetAllDepartments();
            if (departments.Any())
            {
                Console.WriteLine("\nAvailable Departments:");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"{"ID",-5} {"Name",-30}");
                Console.WriteLine(new string('-', 35));
                Console.ResetColor();
                
                foreach (var dept in departments)
                {
                    Console.WriteLine($"{dept.DepartmentId,-5} {dept.Name,-30}");
                }
                
                Console.WriteLine("\nLeave blank if you don't want to assign a department now.");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("Enter Department ID: ");
                Console.ResetColor();
                
                string deptIdInput = Console.ReadLine();
                int? departmentId = null;
                
                if (!string.IsNullOrWhiteSpace(deptIdInput) && int.TryParse(deptIdInput, out int deptId))
                {
                    departmentId = deptId;
                }
                
                try
                {
                    _employeeService.AddEmployee(firstName, lastName, departmentId);
                    PrintMessage("\n✓ Employee added successfully!", ConsoleColor.Green);
                }
                catch (Exception ex)
                {
                    PrintMessage($"\n✗ Error: {ex.Message}", ConsoleColor.Red);
                }
            }
            else
            {
                try
                {
                    _employeeService.AddEmployee(firstName, lastName);
                    PrintMessage("\n✓ Employee added successfully!", ConsoleColor.Green);
                    PrintMessage("\nNote: No departments exist yet. You can assign a department later.", ConsoleColor.Yellow);
                }
                catch (Exception ex)
                {
                    PrintMessage($"\n✗ Error: {ex.Message}", ConsoleColor.Red);
                }
            }
        }

        private void AddDepartment()
        {
            Console.Clear();
            PrintHeader("ADD DEPARTMENT");
            
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Enter Department Name: ");
            Console.ResetColor();
            string name = Console.ReadLine();

            try
            {
                _departmentService.AddDepartment(name);
                PrintMessage("\n✓ Department added successfully!", ConsoleColor.Green);
            }
            catch (Exception ex)
            {
                PrintMessage($"\n✗ Error: {ex.Message}", ConsoleColor.Red);
            }
        }

        private void AddProject()
        {
            Console.Clear();
            PrintHeader("ADD PROJECT");
            
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Enter Project Name: ");
            Console.ResetColor();
            string name = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Enter Start Date (yyyy-mm-dd): ");
            Console.ResetColor();
            
            DateTime startDate;
            while (!DateTime.TryParse(Console.ReadLine(), out startDate))
            {
                PrintMessage("Invalid date format. Please use yyyy-mm-dd format.", ConsoleColor.Red);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("Enter Start Date (yyyy-mm-dd): ");
                Console.ResetColor();
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Enter End Date (yyyy-mm-dd or leave empty): ");
            Console.ResetColor();
            string endDateInput = Console.ReadLine();
            
            DateTime? endDate = null;
            if (!string.IsNullOrWhiteSpace(endDateInput))
            {
                while (!DateTime.TryParse(endDateInput, out DateTime parsedEndDate))
                {
                    PrintMessage("Invalid date format. Please use yyyy-mm-dd format or leave empty.", ConsoleColor.Red);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("Enter End Date (yyyy-mm-dd or leave empty): ");
                    Console.ResetColor();
                    endDateInput = Console.ReadLine();
                    
                    if (string.IsNullOrWhiteSpace(endDateInput))
                        break;
                }
                
                if (!string.IsNullOrWhiteSpace(endDateInput))
                    endDate = DateTime.Parse(endDateInput);
            }

            try
            {
                _projectService.AddProject(name, startDate, endDate);
                PrintMessage("\n✓ Project added successfully!", ConsoleColor.Green);
            }
            catch (Exception ex)
            {
                PrintMessage($"\n✗ Error: {ex.Message}", ConsoleColor.Red);
            }
        }


        private void EditEmployee()
        {
            Console.Write("Enter Employee ID to edit: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Enter New First Name (leave empty to keep current): ");
            string firstName = Console.ReadLine();

            Console.Write("Enter New Last Name (leave empty to keep current): ");
            string lastName = Console.ReadLine();

            _employeeService.EditEmployee(id, firstName, lastName);
            Console.WriteLine("Employee updated successfully!");
        }

        private void AssignEmployeeToDepartment()
        {
            Console.Write("Enter Employee ID: ");
            int employeeId = int.Parse(Console.ReadLine());

            Console.Write("Enter Department ID: ");
            int departmentId = int.Parse(Console.ReadLine());

            _employeeService.AssignToDepartment(employeeId, departmentId);
            Console.WriteLine("Employee assigned to department successfully!");
        }

        private void AssignEmployeeToProject()
        {
            Console.Write("Enter Employee ID: ");
            int employeeId = int.Parse(Console.ReadLine());

            Console.Write("Enter Project ID: ");
            int projectId = int.Parse(Console.ReadLine());

            Console.Write("Enter Role (e.g., Manager, Developer, Tester): ");
            string role = Console.ReadLine();

            _projectService.AssignEmployeeToProject(employeeId, projectId, role);

            Console.WriteLine("Employee assigned to project successfully!");
        }


        private void RemoveEmployeeFromProject()
        {
            Console.Write("Enter Employee ID: ");
            int employeeId = int.Parse(Console.ReadLine());

            Console.Write("Enter Project ID: ");
            int projectId = int.Parse(Console.ReadLine());

            _projectService.RemoveEmployeeFromProject(employeeId, projectId);
            Console.WriteLine("Employee removed from project successfully!");
        }

        private void EditDepartmentData()
        {
            Console.Write("Enter Department ID to edit: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Enter New Name (leave empty to keep current): ");
            string name = Console.ReadLine();

            _departmentService.EditDepartment(id, name);
            Console.WriteLine("Department updated successfully!");
        }

        private void EditProjectData()
        {
            Console.Write("Enter Project ID to edit: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Enter New Name (leave empty to keep current): ");
            string name = Console.ReadLine();

            Console.Write("Enter New Start Date (yyyy-mm-dd or empty): ");
            string startInput = Console.ReadLine();
            DateTime? startDate = string.IsNullOrEmpty(startInput) ? null : DateTime.Parse(startInput);

            Console.Write("Enter New End Date (yyyy-mm-dd or empty): ");
            string endInput = Console.ReadLine();
            DateTime? endDate = string.IsNullOrEmpty(endInput) ? null : DateTime.Parse(endInput);


            _projectService.EditProject(id, name, startDate, endDate);
            Console.WriteLine("Project updated successfully!");
        }

        private void DeleteEmployee()
        {
            Console.Clear();
            PrintHeader("DELETE EMPLOYEE");
            
            Console.WriteLine();
            // Display all employees first
            var employees = _employeeService.GetAllEmployees();
            if (!employees.Any())
            {
                PrintMessage("No employees found to delete.", ConsoleColor.Yellow);
                return;
            }
            
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"{"ID",-5} {"Name",-30}");
            Console.WriteLine(new string('-', 35));
            Console.ResetColor();
            
            foreach (var emp in employees)
            {
                Console.WriteLine($"{emp.EmployeeId,-5} {emp.FirstName + " " + emp.LastName,-30}");
            }
            
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("Enter Employee ID to delete: ");
            Console.ResetColor();
            
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                PrintMessage("Invalid ID format. Please enter a number.", ConsoleColor.Red);
                return;
            }
            
            // Confirm deletion
            var employee = _employeeService.GetEmployeeById(id);
            if (employee == null)
            {
                PrintMessage($"Employee with ID {id} not found.", ConsoleColor.Red);
                return;
            }
            
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"Are you sure you want to delete employee {employee.FirstName} {employee.LastName}? (y/n): ");
            Console.ResetColor();
            
            if (Console.ReadLine().Trim().ToLower() != "y")
            {
                PrintMessage("Deletion cancelled.", ConsoleColor.Yellow);
                return;
            }
            
            try
            {
                _employeeService.DeleteEmployee(id);
                PrintMessage("\n✓ Employee deleted successfully!", ConsoleColor.Green);
            }
            catch (Exception ex)
            {
                PrintMessage($"\n✗ Error: {ex.Message}", ConsoleColor.Red);
            }
        }

        private void DeleteDepartment()
        {
            Console.Clear();
            PrintHeader("DELETE DEPARTMENT");
            
            Console.WriteLine();
            // Display all departments first
            var departments = _departmentService.GetAllDepartments();
            if (!departments.Any())
            {
                PrintMessage("No departments found to delete.", ConsoleColor.Yellow);
                return;
            }
            
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"{"ID",-5} {"Name",-30} {"Employee Count",-15}");
            Console.WriteLine(new string('-', 50));
            Console.ResetColor();
            
            foreach (var dept in departments)
            {
                Console.WriteLine($"{dept.DepartmentId,-5} {dept.Name,-30} {dept.Employees.Count,-15}");
            }
            
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("Enter Department ID to delete: ");
            Console.ResetColor();
            
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                PrintMessage("Invalid ID format. Please enter a number.", ConsoleColor.Red);
                return;
            }
            
            // Confirm deletion
            var department = _departmentService.GetDepartmentById(id);
            if (department == null)
            {
                PrintMessage($"Department with ID {id} not found.", ConsoleColor.Red);
                return;
            }
            
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"Are you sure you want to delete department {department.Name}? (y/n): ");
            Console.ResetColor();
            
            if (Console.ReadLine().Trim().ToLower() != "y")
            {
                PrintMessage("Deletion cancelled.", ConsoleColor.Yellow);
                return;
            }
            
            try
            {
                _departmentService.DeleteDepartment(id);
                PrintMessage("\n✓ Department deleted successfully!", ConsoleColor.Green);
            }
            catch (Exception ex)
            {
                PrintMessage($"\n✗ Error: {ex.Message}", ConsoleColor.Red);
            }
        }

        private void DeleteProject()
        {
            Console.Clear();
            PrintHeader("DELETE PROJECT");
            
            Console.WriteLine();
            // Display all projects first
            var projects = _projectService.GetAllProjects();
            if (!projects.Any())
            {
                PrintMessage("No projects found to delete.", ConsoleColor.Yellow);
                return;
            }
            
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"{"ID",-5} {"Name",-30} {"Employee Count",-15}");
            Console.WriteLine(new string('-', 50));
            Console.ResetColor();
            
            foreach (var proj in projects)
            {
                Console.WriteLine($"{proj.ProjectId,-5} {proj.Name,-30} {proj.EmployeeProjects.Count,-15}");
            }
            
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("Enter Project ID to delete: ");
            Console.ResetColor();
            
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                PrintMessage("Invalid ID format. Please enter a number.", ConsoleColor.Red);
                return;
            }
            
            // Confirm deletion
            var project = _projectService.GetProjectById(id);
            if (project == null)
            {
                PrintMessage($"Project with ID {id} not found.", ConsoleColor.Red);
                return;
            }
            
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"Are you sure you want to delete project {project.Name}? (y/n): ");
            Console.ResetColor();
            
            if (Console.ReadLine().Trim().ToLower() != "y")
            {
                PrintMessage("Deletion cancelled.", ConsoleColor.Yellow);
                return;
            }
            
            try
            {
                _projectService.DeleteProject(id);
                PrintMessage("\n✓ Project deleted successfully!", ConsoleColor.Green);
            }
            catch (Exception ex)
            {
                PrintMessage($"\n✗ Error: {ex.Message}", ConsoleColor.Red);
            }
        }

        private void DisplayEmployees()
        {
            Console.Clear();
            PrintHeader("EMPLOYEE LIST");
            
            var employees = _employeeService.GetAllEmployees();
            if (!employees.Any())
            {
                PrintMessage("No employees found.", ConsoleColor.Yellow);
                return;
            }
            
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"{"ID",-5} {"Name",-30} {"Department",-20} {"Projects",-40}");
            Console.WriteLine(new string('-', 95));
            Console.ResetColor();
            
            foreach (var emp in employees)
            {
                Console.WriteLine($"{emp.EmployeeId,-5} {emp.FirstName + " " + emp.LastName,-30} {emp.Department?.Name ?? "None",-20} {(emp.EmployeeProjects.Any() ? string.Join(", ", emp.EmployeeProjects.Select(ep => ep.Project.Name)) : "None"),-40}");
            }
        }

        private void DisplayDepartments()
        {
            Console.Clear();
            PrintHeader("DEPARTMENT LIST");
            
            var departments = _departmentService.GetAllDepartments();
            if (!departments.Any())
            {
                PrintMessage("No departments found.", ConsoleColor.Yellow);
                return;
            }
            
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"{"ID",-5} {"Name",-30} {"Employee Count",-15}");
            Console.WriteLine(new string('-', 50));
            Console.ResetColor();
            
            foreach (var dept in departments)
            {
                Console.WriteLine($"{dept.DepartmentId,-5} {dept.Name,-30} {dept.Employees.Count,-15}");
            }
        }

        private void DisplayProjects()
        {
            Console.Clear();
            PrintHeader("PROJECT LIST");
            
            var projects = _projectService.GetAllProjects();
            if (!projects.Any())
            {
                PrintMessage("No projects found.", ConsoleColor.Yellow);
                return;
            }
            
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"{"ID",-5} {"Name",-30} {"Start Date",-12} {"End Date",-12} {"Employee Count",-15}");
            Console.WriteLine(new string('-', 74));
            Console.ResetColor();
            
            foreach (var proj in projects)
            {
                Console.WriteLine($"{proj.ProjectId,-5} {proj.Name,-30} {proj.StartDate:yyyy-MM-dd,-12} {(proj.EndDate.HasValue ? proj.EndDate.Value.ToString("yyyy-MM-dd") : "N/A"),-12} {proj.EmployeeProjects.Count,-15}");
            }
        }
        private void DisplayMenu()
        {
            Console.Clear();
            PrintHeader("COMPANY MANAGEMENT SYSTEM");
            
            Console.WriteLine();
            Console.WriteLine(" Use ↑/↓ arrows to navigate, Enter to select, or press the number key");
            Console.WriteLine(" Press Esc to exit");
            Console.WriteLine();
            
            // Update which item is highlighted
            for (int i = 0; i < _menuItems.Count; i++)
            {
                _menuItems[i].IsHighlighted = (i == _selectedIndex);
                _menuItems[i].Display();
            }
        }
        
        private void PrintHeader(string text)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            
            string headerText = $" {text} ";
            int padding = (Console.WindowWidth - headerText.Length) / 2;
            string paddedText = new string(' ', padding) + headerText + new string(' ', padding);
            
            Console.WriteLine(paddedText);
            Console.ResetColor();
        }
        
        private void PrintMessage(string message, ConsoleColor color = ConsoleColor.White)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public void Run()
        {
            bool exitRequested = false;
            
            while (!exitRequested)
            {
                DisplayMenu();
                
                var key = Console.ReadKey(true).Key;
                
                switch (key)
                {
                    case ConsoleKey.UpArrow:
                        _selectedIndex = (_selectedIndex > 0) ? _selectedIndex - 1 : _menuItems.Count - 1;
                        break;
                        
                    case ConsoleKey.DownArrow:
                        _selectedIndex = (_selectedIndex < _menuItems.Count - 1) ? _selectedIndex + 1 : 0;
                        break;
                        
                    case ConsoleKey.Enter:
                        Console.Clear();
                        _menuItems[_selectedIndex].Action();
                        Console.WriteLine("\nPress any key to continue...");
                        Console.ReadKey(true);
                        break;
                        
                    case ConsoleKey.Escape:
                        exitRequested = true;
                        break;
                        
                    default:
                        // Check if a number key was pressed
                        string keyChar = key.ToString();
                        if (keyChar.StartsWith("D") && keyChar.Length > 1)
                        {
                            string digitPressed = keyChar.Substring(1);
                            // Try to find the menu item with this number
                            var menuItem = _menuItems.FirstOrDefault(x => x.Key == digitPressed);
                            if (menuItem != null)
                            {
                                Console.Clear();
                                menuItem.Action();
                                Console.WriteLine("\nPress any key to continue...");
                                Console.ReadKey(true);
                            }
                            // For double digit menu items (10 and above)
                            else if (int.TryParse(digitPressed, out int digit) && digit == 1)
                            {
                                // Wait for the second digit
                                var nextKey = Console.ReadKey(true).Key;
                                string nextKeyChar = nextKey.ToString();
                                if (nextKeyChar.StartsWith("D") && nextKeyChar.Length > 1)
                                {
                                    string secondDigit = nextKeyChar.Substring(1);
                                    string combinedKey = "1" + secondDigit;
                                    menuItem = _menuItems.FirstOrDefault(x => x.Key == combinedKey);
                                    if (menuItem != null)
                                    {
                                        Console.Clear();
                                        menuItem.Action();
                                        Console.WriteLine("\nPress any key to continue...");
                                        Console.ReadKey(true);
                                    }
                                }
                            }
                        }
                        break;
                }
            }
        }
     
        private void Exit()
        {
            Console.Clear();
            PrintHeader("GOODBYE!");
            Console.WriteLine("\nThank you for using the Company Management System.");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey(true);
            Environment.Exit(0);
        }
    }
}
