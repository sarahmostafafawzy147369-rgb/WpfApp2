using System.Linq;
using System.Windows;
using WpfApp2.Data;
using WpfApp2.Models;

namespace WpfApp2.Windows
{
    public partial class AddGradeWindow : Window
    {
        public AddGradeWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            using (var db = new AppDbContext())
            {
                cmbStudent.ItemsSource = db.Students.ToList();
                cmbStudent.DisplayMemberPath = "Name";
                cmbStudent.SelectedValuePath = "StudentId";

                // لو المواد مش موجودة في أول مرة نضيفها
                if (!db.Subjects.Any())
                {
                    db.Subjects.AddRange(
                        new Subject { SubjectName = "Math" },
                        new Subject { SubjectName = "Science" },
                        new Subject { SubjectName = "English" }
                    );
                    db.SaveChanges();
                }

                cmbSubject.ItemsSource = db.Subjects.ToList();
                cmbSubject.DisplayMemberPath = "SubjectName";
                cmbSubject.SelectedValuePath = "SubjectId";
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (cmbStudent.SelectedValue == null || cmbSubject.SelectedValue == null)
            {
                MessageBox.Show("Please select both student and subject.");
                return;
            }

            using (var db = new AppDbContext())
            {
                var grade = new Grade
                {
                    StudentId = (int)cmbStudent.SelectedValue,
                    SubjectId = (int)cmbSubject.SelectedValue,
                    Score = double.Parse(txtScore.Text)
                };
                db.Grades.Add(grade);
                db.SaveChanges();
            }

            MessageBox.Show("Grade added successfully!");
            this.Close();
        }
    }
}
