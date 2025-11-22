using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_EFcore_1
{
    [Table("DepartmentTable")]
    internal class Departments
    {
        [Key]
        public int DeptId { get; set; }
        [Column(name: "DepartmentName", TypeName = "varchar")]
        [MaxLength(50, ErrorMessage = "Department Name cant be over 50 char ")]
        [MinLength(3, ErrorMessage = "Department Name cant be less than 3 char")]

        public string? DeptName { get; set; }
        
        public  DateTime HiringDate { get; set; }
    }
}
