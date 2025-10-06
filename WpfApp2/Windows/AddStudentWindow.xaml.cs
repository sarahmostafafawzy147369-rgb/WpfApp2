using System.Windows;
using WpfApp2.Data;
using WpfApp2.Models;

namespace WpfApp2.Windows
{
    public partial class AddStudentWindow : Window
    {
        public AddStudentWindow()
        {
            InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new AppDbContext())
            {
                var student = new Student { Name = txtName.Text };
                db.Students.Add(student);
                db.SaveChanges();
            }
            MessageBox.Show("Student Added Successfully!");
            this.Close();
        }
    }
}
