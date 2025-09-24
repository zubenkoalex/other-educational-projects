using Ex.Models;
using Microsoft.EntityFrameworkCore;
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

namespace Ex
{
    /// <summary>
    /// Логика взаимодействия для OwnInvWindow.xaml
    /// </summary>
    public partial class OwnInvWindow : Window
    {
        int id;
        public OwnInvWindow(int id)
        {
            InitializeComponent();
            this.id = id;
            using (Exam1Context db = new Exam1Context())
            {
                db.Inventories.Where(i => i.Reader == id).Include(i => i.ReaderNavigation).Load();
                InvDG.ItemsSource = db.Inventories.Local.ToBindingList();
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            UserWindow userWindow = new UserWindow(id);
            this.Close();
            userWindow.Show();  
        }
    }
}
