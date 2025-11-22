using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Assignment_EFcore_1
{
    [Table("StudentTable")]
    internal class Students
    {
        [Key]
        public int StId { get; set; }
        [Column(name:"StudentFirstName",TypeName ="varchar")]
        [MaxLength(50, ErrorMessage = "First Name cant be over 50 char ")]
        [MinLength(3,ErrorMessage ="First Name cant be less than 3 char")]
        public string? FName { get; set; }
        
        [MaxLength(50, ErrorMessage = "")]

        public string? LName { get; set; }

        public int Age { get; set; }
        [Column(name: "StudentFirstAddress", TypeName = "varchar")]
        [MaxLength(50, ErrorMessage = "First Name cant be over 50 char ")]
        [MinLength(3, ErrorMessage = "First Name cant be less than 3 char")]

        public string? Address { get; set; }
    }
}
