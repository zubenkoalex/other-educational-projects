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
    /// Логика взаимодействия для UserWindow.xaml
    /// </summary>
    public partial class UserWindow : Window
    {
        public void Update(Exam1Context db)
        {
            db.Inventories.Include(i => i.ReaderNavigation).Load();
            InvDG.ItemsSource = db.Inventories.Local.ToBindingList();
           
        }
        int id;
        public UserWindow(int id)
        {
            this.id = id;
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
            if (InvDG.SelectedItem != null)
            {

                try
                {
                    using (Exam1Context db = new Exam1Context())
                    {

                        User user = new User();
                        Inventory inv = new Inventory();
                        user = db.Users.Find(id);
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
            if (InvDG.SelectedItem != null )
            {


                using (Exam1Context db = new Exam1Context())
                {

                    User user = new User();
                    Inventory inv = new Inventory();
                    user = db.Users.Find(id);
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

        private void OwnInvButton_Click(object sender, RoutedEventArgs e)
        {
            OwnInvWindow ownInvWindow = new OwnInvWindow(id);
            this.Close();
            ownInvWindow.Show();
        }
    }
}
