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
    /// Логика взаимодействия для EditStatus.xaml
    /// </summary>
    public partial class EditStatus : Window
    {
        private void LoadData()
        {
            using (var context = new Paul4Context())
            {
                List<Bid> bids = context.Bids.ToList();

            }
        }
        private Bid bid;
        public EditStatus(Bid bid)
        {
            InitializeComponent();
            
            LoadData();
            this.bid = bid;
            BoxStatus.ItemsSource = bid.Status;
            //BoxStatus.SelectedItem = bid.Status;
        }

        private void Update_Status_Click(object sender, RoutedEventArgs e)
        {
            if (BoxStatus.SelectedItem != null)
            {
                bid.Status = (string)BoxStatus.SelectedItem;
                DialogResult = true;
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
