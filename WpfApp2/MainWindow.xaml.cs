using System.Windows;
using WpfApp2.Windows;

namespace WpfApp2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnAddStudent_Click(object sender, RoutedEventArgs e)
        {
            new AddStudentWindow().ShowDialog();
        }

        private void btnAddGrade_Click(object sender, RoutedEventArgs e)
        {
            new AddGradeWindow().ShowDialog();
        }

        private void btnViewStudents_Click(object sender, RoutedEventArgs e)
        {
            new ViewStudentsWindow().ShowDialog();
        }
    }
}
