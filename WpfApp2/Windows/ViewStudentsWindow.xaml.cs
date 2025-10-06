using System.Linq;
using System.Windows;
using WpfApp2.Data;

namespace WpfApp2.Windows
{
    public partial class ViewStudentsWindow : Window
    {
        public ViewStudentsWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            using (var db = new AppDbContext())
            {
                var students = db.Students
                    .Select(s => new
                    {
                        s.Name,
                        Grades = s.Grades.Select(g => g.Score),
                        Average = s.Grades.Any() ? s.Grades.Average(g => g.Score) : 0
                    })
                    .ToList();

                dataGrid.ItemsSource = students;
            }
        }
    }
}
