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
    public partial class AddRequestWindow : Window
    {
        public Request NewRequest { get; set; }
        public AddRequestWindow()
        {
            InitializeComponent();
            TypeComboBox.ItemsSource = Enum.GetValues(typeof(Type));
            StatusComboBox.ItemsSource = Enum.GetValues(typeof(Status));
        }

        private void Add_Button_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(ArticleTextBox.Text) && !string.IsNullOrWhiteSpace(TypeComboBox.Text) &&
                !string.IsNullOrWhiteSpace(StatusComboBox.Text))
            {
                NewRequest = new()
                {
                    Article = ArticleTextBox.Text,
                    Type = (Type)TypeComboBox.SelectedItem,
                    Description = DescriptionTextBox.Text,
                    IssueDate = DateOnly.FromDateTime(IssueDateDatePicker.SelectedDate.Value),
                    Status = (Status)StatusComboBox.SelectedItem
                };
                MessageBox.Show("Заявка успешно добавлена");
                DialogResult = true;
                return;
            }
            else
            {
                MessageBox.Show("Заполните все поля заявки");
            }
        }

        private void Cancel_Button_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
