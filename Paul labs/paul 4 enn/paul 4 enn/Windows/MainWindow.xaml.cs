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
using Microsoft.EntityFrameworkCore;
using paul_4_enn.Data;
using paul_4_enn.Models;
using paul_4_enn.Windows;
using static System.Reflection.Metadata.BlobBuilder;

namespace paul_4_enn;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
   
    Paul4Context _context = new Paul4Context();
    public ObservableCollection<Bid> Bids { get; set; } = new ObservableCollection<Bid>();
    public Bid SelectedBid { get; set; }

    public MainWindow()
    {
        InitializeComponent();
        LoadData();
        Bids = new ObservableCollection<Bid>(_context.Bids);
    }

    private void LoadData()
    {
        using (var context = new Paul4Context())
        {
            List<Bid> bids = context.Bids.ToList();
            

            ListView.ItemsSource = bids;
        }
    }
    private void BoxFindElement_KeyUp(object sender, KeyEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(BoxFind.Text))
        {
            ListView.ItemsSource = _context.Bids;
        }
        else
        {
            ListView.ItemsSource = (from bid in _context.Bids
                                        from model in bid.ModelAuto
                                    where bid.TypeAuto.Contains(BoxFind.Text)
                                        || model.ToString().Contains(BoxFind.Text)
                                        select bid).Distinct();

            //ListViewBook.ItemsSource = _context.Books.Where(q => q.Name.Contains(BoxFindElement.Text) || q.Genre.Where());
        }
    }

    

    private void ResetButton_Click(object sender, RoutedEventArgs e)
    {
        LoadData();
        //SearchBox.Text = "";
    }

    private void EditStatus_Click(object sender, RoutedEventArgs e)
    {
        EditStatus _updateStatusBook = new EditStatus(SelectedBid);

        _updateStatusBook.ShowDialog();

        if (_updateStatusBook.DialogResult == true)
        {
            ListView.Items.Refresh();
        }
    }
    private void EditBid_Click(object sender, RoutedEventArgs e)
    {
        UpdateBid _updateWindow = new UpdateBid(SelectedBid);

        _updateWindow.ShowDialog();

        if (_updateWindow.DialogResult == true)
        {
            ListView.Items.Refresh();
        }
    }
    private void EditClient_Click(object sender, RoutedEventArgs e)
    {
        updateclient _addAndEditReader = new updateclient((Bid)ListView.SelectedItem);

        _addAndEditReader.ShowDialog();
        if (_addAndEditReader.DialogResult == true)
        {
            ListView.Items.Refresh();
        }
    }
    private void RemoveBid_Click(object sender, RoutedEventArgs e)
    {
        _context.Bids.Remove((Bid)ListView.SelectedItem);
        ListView.ItemsSource = new ObservableCollection<Bid>(_context.Bids);
        ListView.Items.Refresh();
    }
}