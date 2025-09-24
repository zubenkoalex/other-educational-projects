using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using semir_6.Model;

namespace semir_6.View
{
    /// <summary>
    /// Логика взаимодействия для AddCourseWindow.xaml
    /// </summary>
    public partial class AddCourseWindow : Window
    {
        public Course Course;
        public AddCourseWindow()
        {
            InitializeComponent();
        }

        private void Button_Save(object sender, RoutedEventArgs e)
        {
            if(!string.IsNullOrEmpty(BoxName.Text)&& !string.IsNullOrEmpty(BoxTime.Text))
            {
                Course = new Course()
                {
                    Name = BoxName.Text,
                    Start = DateTime.Parse(BoxTime.Text)
                };
                DialogResult = true;
                return;
            }
            else
            {
                MessageBox.Show("Введите все поля");
            }
        }

        private void Button_Close(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            return;
        }
    }
}
