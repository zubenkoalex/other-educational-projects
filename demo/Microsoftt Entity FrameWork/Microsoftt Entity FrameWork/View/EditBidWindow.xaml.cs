using System.Windows;
using Microsoftt_Entity_FrameWork.Models;

namespace Microsoftt_Entity_FrameWork.View
{
    public partial class EditBidWindow : Window
    {
        public Bid NewBid { get; set; }
        public EditBidWindow(Bid bid)
        {
            InitializeComponent();
            ArticelTextBox.Text = bid.Article;
            ShortDescriptionTextBox.Text = bid.ShortDescription;
            TypeTextBox.Text = bid.Type;
            DescriptionTextBox.Text = bid.Description;
            DateAddedDatePicker.SelectedDate = bid.DateAdded.ToDateTime(TimeOnly.MinValue);
            StatusComboBox.ItemsSource = Enum.GetValues(typeof(Status));
            StatusComboBox.SelectedItem = bid.Status;
        }

        private void Edit_Button_Click(object sender, RoutedEventArgs e)
        {
            NewBid = new()
            {
                Article = ArticelTextBox.Text,
                ShortDescription = ShortDescriptionTextBox.Text,
                Type = TypeTextBox.Text,
                Description = DescriptionTextBox.Text,
                DateAdded = DateOnly.FromDateTime(DateAddedDatePicker.SelectedDate.Value),
                Status = (Status)StatusComboBox.SelectedItem
            };

            DialogResult = true;
        }

        private void Close_Button_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
