using Ex.Models;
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
    /// Логика взаимодействия для AddUpdateWindow.xaml
    /// </summary>
    public partial class AddUpdateWindow : Window
    {
        int id;
        public AddUpdateWindow(int id)
        {
            this.id = id;
            InitializeComponent();
            switch(id)
            {
                case -1:
                    Label1.Content = "ОКНО ДОБАВЛЕНИЯ";
                    RedButton.Visibility = Visibility.Hidden;
                    StateCB.Visibility = Visibility.Hidden;
                    break;
                default:
                    Label1.Content = "ОКНО РЕДАКТИРОВАНИЯ";
                    AddButton.Visibility = Visibility.Hidden;
                    using (Exam1Context db = new Exam1Context())
                    {
                        Inventory inv = new Inventory();
                        inv = db.Inventories.Find(id);
                        InvNumTxb.Text = inv.InvNum;
                        NameTxb.Text = inv.Name;
                        TypeTxb.Text = inv.Type;
                        DescriptionTxb.Text = inv.Descritpion;

                    }
                    break;
            }

        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            AdminWindow adminWindow = new AdminWindow();
            this.Close();
            adminWindow.Show();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (InvNumTxb.Text != null && NameTxb.Text != null && TypeTxb.Text != null && DescriptionTxb.Text != null)
            {
                Inventory inv = new Inventory();
                inv.Name = NameTxb.Text;
                inv.Type = TypeTxb.Text;
                inv.Descritpion = DescriptionTxb.Text;
                inv.InvNum = InvNumTxb.Text;
                inv.PubDate = DateOnly.FromDateTime(DateTime.Now);
                inv.Reader = null;
                inv.State = "в наличии";
                inv.ReaderNavigation = null;
                using (Exam1Context db = new Exam1Context())
                {
                    db.Inventories.Add(inv);
                    db.SaveChanges();
                    MessageBox.Show("элемент добавлен");
                    
                }

            }
            else MessageBox.Show("введите все данные");
        }

        private void RedButton_Click(object sender, RoutedEventArgs e)
        {
            using (Exam1Context db = new Exam1Context())
            {
                Inventory inv = new Inventory();
                inv = db.Inventories.Find(id);
                inv.State = StateCB.Text;
                inv.Name = NameTxb.Text;
                inv.Descritpion = DescriptionTxb.Text;
                inv.Type = TypeTxb.Text;
                inv.InvNum = InvNumTxb.Text;

                db.Update(inv);
                db.SaveChanges();
                MessageBox.Show("данные обновленны");
            }
        }
    }
}
