using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjectITI.Models;

namespace ProjectITI.Interfaces
{
    internal interface IDepartmentService
    {
        void AddDepartment(string name);
        void EditDepartment(int id, string name);
        void DeleteDepartment(int id);
        IEnumerable<Department> GetAllDepartments();
        Department GetDepartmentById(int id);
        int GetEmployeeCount(int departmentId);
    }
}
