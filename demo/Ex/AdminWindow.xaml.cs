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
    /// Логика взаимодействия для AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
       public void Update(Exam1Context db)
        {
            db.Inventories.Include(i => i.ReaderNavigation).Load();
            InvDG.ItemsSource = db.Inventories.Local.ToBindingList();
            db.Users.Include(u => u.RoleNavigation).Load();
            UserDG.ItemsSource = db.Users.Local.ToBindingList();
        }
        public AdminWindow()
        {
            InitializeComponent();
            using (Exam1Context db = new Exam1Context())
            {
                Update(db);  
            }
        }

        private void UnLogButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            this.Close();
            mainWindow.Show();
        }

        private void GiveButton_Click(object sender, RoutedEventArgs e)
        {
            if (InvDG.SelectedItem != null && UserDG.SelectedItem != null)
            {
               
                try
                {
                    using (Exam1Context db = new Exam1Context())
                    {
                       
                        User user = new User();
                        Inventory inv = new Inventory();
                        user = db.Users.Find((UserDG.SelectedItem as User).Id);
                        inv = db.Inventories.Find((InvDG.SelectedItem as Inventory).Id);
                        if (inv.State == "в наличии")
                        {
                            inv.Reader = user.Id;
                            inv.ReaderNavigation = user;
                            inv.State = "выдана";
                            user.Inventories.Add(inv);

                            db.Update(inv);
                            db.Update(user);
                            db.SaveChanges();
                            Update(db);
                            MessageBox.Show(inv.Name + " присвоено " + user.Name);
                        }
                        else MessageBox.Show("Нельзя взять");
 
                    }
                }
                catch
                {
                    throw new Exception("не воркает");
                }
            }
            else MessageBox.Show("выберите нужный инвентарь и пользователя");

        }

        private void TakeButton_Click(object sender, RoutedEventArgs e)
        {
            if (InvDG.SelectedItem != null && UserDG.SelectedItem != null)
            {

               
                    using (Exam1Context db = new Exam1Context())
                    {

                        User user = new User();
                        Inventory inv = new Inventory();
                        user = db.Users.Find((UserDG.SelectedItem as User).Id);
                        inv = db.Inventories.Find((InvDG.SelectedItem as Inventory).Id);
                        if (inv.State == "выдана")
                        {
                            inv.Reader = null;
                            inv.ReaderNavigation = null;
                            inv.State = "в наличии";
                            user.Inventories.Remove(inv);

                            db.Update(inv);
                            db.Update(user);
                            db.SaveChanges();
                            Update(db);
                            MessageBox.Show(inv.Name + " списано с " + user.Name);
                        }
                        else MessageBox.Show("Нельзя списать");

                    }
                
                
            }
            else MessageBox.Show("выберите нужный инвентарь и пользователя");

        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            AddUpdateWindow addUpdateWindow = new AddUpdateWindow(-1);
            this.Close();
            addUpdateWindow.Show();
        }

        private void RedButton_Click(object sender, RoutedEventArgs e)
        {
            if (InvDG.SelectedItem != null)
            {
                AddUpdateWindow addUpdateWindow = new AddUpdateWindow((InvDG.SelectedItem as Inventory).Id);
                this.Close();
                addUpdateWindow.Show();
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (InvDG.SelectedItem != null)
            {
                using ( Exam1Context db = new Exam1Context())
                {
                    int ind = (InvDG.SelectedItem as Inventory).Id;
                    Inventory inv = db.Inventories.Find(ind);
                    db.Inventories.Remove(inv);
                    db.SaveChanges();
                    MessageBox.Show("удалено");
                    Update(db);
                }
            }
            else MessageBox.Show("выберите элемент");
        }
    }
}
