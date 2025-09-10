
using EmployeeSystem.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeSystem.Models
{
    public class Employee
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }


        public String FullName { get; set; }

        public String Email { get; set; }

        public string Phone { get; set; }

        public DateTime HireDate { get; set; }

        public decimal Salary { get; set; }




        public int DepartmentId { get; set; }
        public Department Department { get; set; }


        public int JobTitleId { get; set; }
        public Jobtitle Title { get; set; }

        public string? ProfileImagePath { get; set; }
        [NotMapped]
        public IFormFile? ImageFile { get; set; }

    }
}

