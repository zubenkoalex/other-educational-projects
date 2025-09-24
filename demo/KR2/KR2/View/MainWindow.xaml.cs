using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Azure.Core;
using KR2.Data;
using KR2.Model;
using KR2.View;
using KR2.View.Authorization;
using Microsoft.EntityFrameworkCore;

namespace KR2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ApplicationContext _context;
        public ObservableCollection<Bid> Bids { get; set; }
        public ObservableCollection<User> Users { get; set; }
        public Bid SelectesViewItem { get; set; }
        public MainWindow()
        {
            _context = new ApplicationContext();
            AuthorizationWindow authorizationWindow = new AuthorizationWindow();

            authorizationWindow.ShowDialog();

            if (authorizationWindow.DialogResult == false)
            {
                Close();
                return;
            }

            InitializeComponent();

            DataContext = this;

            Bids = _context.Bids.Local.ToObservableCollection();
        }

        private void AddBid_Button_Click(object sender, RoutedEventArgs e)
        {
            AddBidWindow addRequestWindow = new AddBidWindow();

            addRequestWindow.ShowDialog();

            if (addRequestWindow.DialogResult == true)
            {
                _context.Bids.Add(addRequestWindow.NewBid);
                _context.SaveChanges();
            }
        }

        private void RemoveBid_Button_Click(object sender, RoutedEventArgs e)
        {
            if (ListViewBid.SelectedIndex != -1)
            {
                _context.Bids.Remove((Bid)ListViewBid.SelectedItem);
                _context.SaveChanges();
            }
            else
            {
                MessageBox.Show("Необходимо выбрать заявку для удаления");
            }
        }

        private void EditBid_Button_Click(object sender, RoutedEventArgs e)
        {
            Bid selectedBid = (Bid)ListViewBid.SelectedItem;
            EditBidWindow editBid = new EditBidWindow(selectedBid);

            editBid.ShowDialog();

            if (editBid.DialogResult == true)
            {
                selectedBid.Article = editBid.NewBid.Article;
                selectedBid.ShortDescription = editBid.NewBid.ShortDescription;
                selectedBid.Type = editBid.NewBid.Type;
                selectedBid.Description = editBid.NewBid.Description;
                selectedBid.DateAdded = editBid.NewBid.DateAdded;
                selectedBid.Status = editBid.NewBid.Status;

                _context.Entry(selectedBid).State = EntityState.Modified;
                _context.Update(selectedBid);
                _context.SaveChanges();
                ListViewBid.Items.Refresh();
            }
            else
            {
                MessageBox.Show("Необходимо выбрать заявку для редактирования");
            }
        }

        private void AddUserToBid_Button_Click(object sender, RoutedEventArgs e)
        {
            if (SelectesViewItem != null)
            {
                AddUserToBid userToBid = new AddUserToBid(_context.Users.ToList());

                userToBid.ShowDialog();

                if (userToBid.DialogResult == true)
                {
                    SelectesViewItem.User = userToBid.SelectUser;
                    _context.Bids.Update(SelectesViewItem);
                    _context.SaveChanges();
                    ListViewBid.Items.Refresh();
                }
            }
            else
            {
                MessageBox.Show("Необходимо выбрать заявку для назначения к ней Пользователя");
            }
        }

        private void RemoveUserFromBid_Button_Click(object sender, RoutedEventArgs e)
        {

            if (ListViewBid.SelectedItem is Bid selectedBid)
            {

                selectedBid.User = null;
                _context.SaveChanges();
                ListViewBid.Items.Refresh();
                MessageBox.Show("Пользователь успешно откреплён от заявки");
            }
            else
            {
                MessageBox.Show("Необходимо выбрать заявку для открепления пользователя");
            }
        }

    }
}
