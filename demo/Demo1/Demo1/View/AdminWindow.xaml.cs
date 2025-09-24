
using System.Collections.ObjectModel;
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
using Demo1.Data;
using Demo1.Models;
using Microsoft.EntityFrameworkCore;

namespace Demo1.View
{
    /// <summary>
    /// Логика взаимодействия для AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        public Demo1Context _context;
        public ObservableCollection<Book> Books { get; set; }
        public AdminWindow()
        {
            InitializeComponent();
            using (Demo1Context db = new Demo1Context())
            {
                Update(db);
                
            }

        }
        public void Update (Demo1Context db)
        {
            db.Books.Include(b => b.ReaderNavigation).Load();
            BookGrid.ItemsSource = db.Books.Local.ToBindingList();
            db.Users.Include(u => u.Roles).Load();
            UserGrid.ItemsSource = db.Users.Local.ToBindingList();
        }


        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (BookGrid.SelectedItems != null)
            {
                using(Demo1Context db = new Demo1Context())
                {
                    int ind = (BookGrid.SelectedItem as Book).Id;
                    Book book = db.Books.Find(ind);
                    db.Books.Remove(book);
                    db.SaveChanges();
                    Update(db);
                }
            }
        
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Drop_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Give_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Redact_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
