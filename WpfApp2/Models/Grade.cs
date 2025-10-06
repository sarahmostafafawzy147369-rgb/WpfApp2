using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WpfApp2.Models
{
    public class Grade
    {
        [Key]
        public int GradeId { get; set; }

        public int StudentId { get; set; }
        public int SubjectId { get; set; }
        public double Score { get; set; }

        [ForeignKey("StudentId")]
        public Student Student { get; set; }

        [ForeignKey("SubjectId")]
        public Subject Subject { get; set; }
    }
}
