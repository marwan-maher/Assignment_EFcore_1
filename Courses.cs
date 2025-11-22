using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_EFcore_1
{
    [Table("CourseTable")]
    internal class Courses
    {
        [Key]
        public int CourseId { get; set; }
        [Column(name: "CourseName", TypeName = "varchar")]
        [MaxLength(100, ErrorMessage = "Course Name cant be over 100 char ")]
        [MinLength(3, ErrorMessage = "Course Name cant be less than 3 char")]
        public string? CourseName { get; set; }

        public int DurationInHours { get; set; }
        [Column(name: "Description", TypeName = "varchar")]
        [MaxLength(250, ErrorMessage = "Description cant be over 250 char ")]
        [MinLength(10, ErrorMessage = "Description cant be less than 10 char")]
        public int Description {get; set;}
    }
}
