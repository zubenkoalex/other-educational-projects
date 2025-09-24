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
using WpfApp1.Models;
using WpfApp1.Windows;

namespace WpfApp1;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    //public List<User> Users { get; set; }

    AddWindow model3 = new AddWindow();
    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;
        ModelWindow1 model1 = new ModelWindow1();
        model1.ShowDialog();

        if (model1.DialogResult == true)
        {
            using (DbContext _context = new DbContext())
            {
                ListViewShape.ItemsSource = _context.Users.ToList();
                //ListViewShape.Items.Refresh();
            }
        }
        else Application.Current.Shutdown();
    }

    private void dop_Click(object sender, RoutedEventArgs e)
    {
        model3.ShowDialog();

        if (model3.DialogResult == true)
        {
            using (DbContext _context = new DbContext())
            {
                ListViewShape.Items.Refresh();
            }
        }
        else Application.Current.Shutdown();
    }
}