using EmployeeSystem.Data;
using System.ComponentModel.DataAnnotations;

namespace EmployeeSystem.Models
{
    public class Department
    {

        [Key]
        public int DeptId { get; set; }

        public String DeptName { get; set; }


        public List<Employee> Employees { get; set; }


    }
}
