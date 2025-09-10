using EmployeeSystem.Models;
using System.Collections.Generic;

namespace EmployeeSystem.ViewModels
{
    public class DashboardViewModel
    {
        public int EmployeesCount { get; set; }
        public int DepartmentsCount { get; set; }
        public int JobTitlesCount { get; set; }

        public List<Employee> Employees { get; set; }
        public List<Department> Departments { get; set; }
        public List<Jobtitle> JobTitles { get; set; }
    }
}
