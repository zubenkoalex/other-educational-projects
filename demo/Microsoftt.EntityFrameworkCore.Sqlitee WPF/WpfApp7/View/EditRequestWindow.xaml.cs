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
using WpfApp7.Model;
using Type = WpfApp7.Model.Type;

namespace WpfApp7.View
{
    public partial class EditRequestWindow : Window
    {
        public Request NewRequest { get; set; }
        public EditRequestWindow(Request request)
        {
            InitializeComponent();
            ArticleTextBox.Text = request.Article;
            TypeComboBox.ItemsSource = Enum.GetValues(typeof(Type));
            TypeComboBox.SelectedItem = request.Type;
            DescriptionTextBox.Text = request.Description;
            IssueDateDatePicker.SelectedDate = request.IssueDate.ToDateTime(TimeOnly.MinValue);
            StatusComboBox.ItemsSource = Enum.GetValues(typeof(Status));
            StatusComboBox.SelectedItem = request.Status;
        }

        private void Edit_Button_Click(object sender, RoutedEventArgs e)
        {
            NewRequest = new()
            {
                Article = ArticleTextBox.Text,
                Type = (Type)TypeComboBox.SelectedItem,
                Description = DescriptionTextBox.Text,
                IssueDate = DateOnly.FromDateTime(IssueDateDatePicker.SelectedDate.Value),
                Status = (Status)StatusComboBox.SelectedItem
            };

            MessageBox.Show("Заявка успешно изменена");
            DialogResult = true;
        }

        private void Cancel_Button_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
