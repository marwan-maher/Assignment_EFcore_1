using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_EFcore_1
{
    [Table("InstructorTable")]
    internal class Instructors
    {
        [Key]
        public int InsId { get; set; }
        [Column(name: "InstructorName", TypeName = "varchar")]
        [MaxLength(50, ErrorMessage = "Instructor Name cant be over 50 char ")]
        [MinLength(3, ErrorMessage = "Instructor Name cant be less than 3 char")]
        public string? InsName { get; set; }
        [Column(name: "InstructorAddress", TypeName = "varchar")]
        [MaxLength(50, ErrorMessage = "Instructor Address cant be over 50 char ")]
        [MinLength(3, ErrorMessage = "Instructor Address cant be less than 3 char")]
        public string? InsAddress { get; set; }
        [Column(TypeName ="decimal(10,2)")]
        public decimal Bouns { get; set; }
        [Column(TypeName = "decimal(10,2)")]

        public decimal Salary { get; set; }
        public DateTime Hour_Rat { get; set; }

    }
}
