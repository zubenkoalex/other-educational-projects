using WpfApp1.DataContext;
using WpfApp1.Model;
using WpfApp1.Model.Users;
using WpfApp1.Windows;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace WpfApp1;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    
        public MainWindow()
        {
            InitializeComponent();

            DataContext = this;

            using (ApplicationContext _context = new ApplicationContext())
            {
                ListViewShape.ItemsSource = _context.Shapes;
            }
        }

        private void AddUser_Click(object sender, RoutedEventArgs e)
        {
            var selectButton = (Button)sender;
            Shape selectedShape = (Shape)selectButton.DataContext;

            AddUserToShapeWindow addUserToShapeWindow = new AddUserToShapeWindow();

            if (addUserToShapeWindow.ShowDialog() == true)
            {
                User _user = (User)addUserToShapeWindow.ListViewUsers.SelectedItem;

                using (ApplicationContext _context = new ApplicationContext())
                {
                    List<Shape> _shapes = (List<Shape>)_context.Shapes;

                    var select = _shapes.Find(q => q.Id == selectedShape.Id);

                    select.User = _user;

                    ListViewShape.Items.Refresh();
                }
            }
        }
 }
