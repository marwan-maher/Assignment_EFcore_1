using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_EFcore_1
{
    [Table("TopicTable")]
    internal class Topics
    {
        [Key]
        public int TopicId { get; set; }
        [Column(name: "TopicName", TypeName = "varchar")]
        [MaxLength(100, ErrorMessage = "Topic Name cant be over 100 char ")]
        [MinLength(3, ErrorMessage = "Topic Name cant be less than 3 char")]
        public string? TopicName { get; set; }
    }
}
