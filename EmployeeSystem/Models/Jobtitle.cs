using EmployeeSystem.Data;
using System.ComponentModel.DataAnnotations;

namespace EmployeeSystem.Models
{
    public class Jobtitle
    {
        [Key]
        public int Id { get; set; }

        public String Title { get; set; }

        public List<Employee> Employees { get; set; }

    }
}
