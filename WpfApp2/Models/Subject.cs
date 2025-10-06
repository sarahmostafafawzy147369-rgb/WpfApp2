using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WpfApp2.Models
{
    public class Subject
    {
        [Key]
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }

        public virtual ICollection<Grade> Grades { get; set; }
    }
}
