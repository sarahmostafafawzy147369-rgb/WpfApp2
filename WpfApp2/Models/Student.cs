using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WpfApp2.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }
        public string Name { get; set; }

        public virtual ICollection<Grade> Grades { get; set; }
    }
}
