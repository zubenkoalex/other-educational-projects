using System.Windows;
using demo2.Data;
using Microsoft.EntityFrameworkCore;
using demo2.Model;

namespace demo2.View
{
    /// <summary>
    /// Логика взаимодействия для AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        public void Update(InvContext db)
        {
            db.Inventories.Include(i => i.ReaderNavigation).Load();
            invDG.ItemsSource = db.Inventories.Local.ToBindingList();
            db.Users.Include(u => u.Role).Load();
            UserDG.ItemsSource = db.Users.Local.ToBindingList();
        }
        public AdminWindow()
        {
            InitializeComponent();
            using (InvContext db = new InvContext())
            {
                Update(db);
            }
        }

        private void Give_Click(object sender, RoutedEventArgs e)
        {
            if (UserDG.SelectedItem != null && invDG.SelectedItem != null)
            {
                using (InvContext db = new InvContext())
                {
                    User user = new User();
                    Inventory inventory = new Inventory();
                    user = db.Users.Find((UserDG.SelectedItem as User).Id);
                    inventory = db.Inventories.Find((invDG.SelectedItem as Inventory).Id);
                    if (inventory.State == "в наличии")
                    {
                        inventory.Reader = user.Id;
                        inventory.ReaderNavigation = user;
                        inventory.State = "Выдана";
                        db.Inventories.Add(inventory);
                        db.Update(user);
                        db.Update(inventory);
                        db.SaveChanges();
                        Update(db);
                        MessageBox.Show("Выдано");
                    }    
                }
            }
        }

        private void Take_Click(object sender, RoutedEventArgs e)
        {
            if (UserDG.SelectedItem != null && invDG.SelectedItem != null)
            {
                using (InvContext db = new InvContext())
                {
                    User user = new User();
                    Inventory inventory = new Inventory();
                    user = db.Users.Find((UserDG.SelectedItem as User).Id);
                    inventory = db.Inventories.Find((invDG.SelectedItem as Inventory).Id);
                    if (inventory.State == "Выдана")
                    {
                        inventory.Reader = null;
                        inventory.ReaderNavigation = null;
                        inventory.State = "в наличии";
                        db.Inventories.Remove(inventory);
                        db.Update(user);
                        db.Update(inventory);
                        db.SaveChanges();
                        Update(db);
                        MessageBox.Show("Списано");
                    }
                }
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Red_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            using (InvContext db = new InvContext())
            {
                if (invDG.SelectedItem != null)
                {
                    Inventory inventory = new Inventory();
                    inventory = db.Inventories.Find((invDG.SelectedItem as Inventory).Id);
                    db.Remove(inventory);
                    db.SaveChanges();
                    Update(db);
                    
                    MessageBox.Show("Удалили ебать");
                }
            }
        }
    }
}
