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
using KR2.Model;

namespace KR2.View
{
    public partial class AddBidWindow : Window
    {
        public Bid NewBid { get; set; }
        public AddBidWindow()
        {
            InitializeComponent();
            StatusComboBox.ItemsSource = Enum.GetValues(typeof(Status));
        }

        private void Add_Button_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(TypeTextBox.Text) && !string.IsNullOrEmpty(StatusComboBox.Text)
                && !string.IsNullOrEmpty(DescriptionTextBox.Text))
            {
                NewBid = new()
                {
                    Article = BidArticleTextBox.Text,
                    ShortDescription =ShortDescriptionTextBox.Text,
                    Type = TypeTextBox.Text,
                    Description = DescriptionTextBox.Text,
                    DateAdded = DateOnly.FromDateTime(DateAddedDatePicker.SelectedDate.Value),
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

        private void Close_Button_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
