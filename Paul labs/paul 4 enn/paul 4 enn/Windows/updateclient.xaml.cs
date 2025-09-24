using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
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
using paul_4_enn.Data;
using paul_4_enn.Models;

namespace paul_4_enn.Windows
{
    /// <summary>
    /// Логика взаимодействия для updateclient.xaml
    /// </summary>
    public partial class updateclient : Window
    {
        Paul4Context _context = new();
        private Bid bid;
        public updateclient(Bid bid = null)
        {
            InitializeComponent();
            this.bid = bid;

            BoxClient.ItemsSource = _context.Clients;

            if (bid.Client != null)
            {
                BoxClient.SelectedItem = bid.Client;
            }
        }
        private void Update_Client_Click(object sender, RoutedEventArgs e)
        {
            if (BoxClient.SelectedItem != null)
            {
                if (bid.Client == null)
                {
                    bid.Client = (Client)BoxClient.SelectedItem;
                    DialogResult = true;
                    MessageBox.Show($"Книга выдана {BoxClient.SelectedItem.ToString()}");
                    return;
                }
                else
                {
                    bid.Client = (Client)BoxClient.SelectedItem;
                    DialogResult = true;
                    MessageBox.Show($"Читатель изменен");
                    return;
                }
            }
            MessageBox.Show("Читать не выбран");
        }
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
