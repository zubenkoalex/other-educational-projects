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
using System.Xml.Linq;
using paul_4_enn.Models;

namespace paul_4_enn.Windows
{
    /// <summary>
    /// Логика взаимодействия для UpdateBid.xaml
    /// </summary>
    public partial class UpdateBid : Window
    {
        private Bid bid;
        public UpdateBid(Bid bid)
        {
            InitializeComponent();
            this.bid = bid;
            BoxDesc.Text = bid.Descriptions;
            ListView1.ItemsSource = bid.Descriptions;
            BoxModel.Text = bid.ModelAuto;
        }
        private void Update_Status_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(BoxDesc.Text) && !string.IsNullOrWhiteSpace(BoxModel.Text))
            {
                bid.Descriptions = BoxDesc.Text;
                bid.ModelAuto = BoxModel.Text;
                DialogResult = true;
            }
            else
            {
                MessageBox.Show("УПС");
            }
        }
        private void addButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(BoxDesc.Text))
            {
                //bid.Descriptions.Add(BoxDesc.Text);
                ListView1.Items.Refresh();
            }
        }
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            if (ListView1.SelectedItem != null)
            {
                //bid.Descriptions.Remove(ListView1.SelectedItem.ToString());
                ListView1.Items.Refresh();
            }
            else
            {
                MessageBox.Show("Выберите жанр из списка");
            }
        }
    }


}

