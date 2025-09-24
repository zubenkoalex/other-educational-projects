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
using demo2.Data;
using demo2.Model;

namespace demo2.View.authorization
{
    /// <summary>
    /// Логика взаимодействия для RegWindow.xaml
    /// </summary>
    public partial class RegWindow : Window
    {
        
        public RegWindow()
        {
            InitializeComponent();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult=true;
            return;

        }

        private void Reg_click(object sender, RoutedEventArgs e)
        {
            if (loginbox.Text != null && passbox.Text != null && namebox.Text != null && surnamebox.Text != null && phonebox.Text != null)
            {
                {
                    User user = new User();
                    user.Login = loginbox.Text;
                    user.Name = namebox.Text;
                    user.Phone = phonebox.Text;
                    user.Password = passbox.Text;
                    user.Surname = surnamebox.Text;
                    user.RegistrationDate = DateOnly.FromDateTime(DateTime.Now);
                    user.RoleId = 2;
                    using (InvContext db = new InvContext())
                    {
                        user.Role = db.Roles.Find(2);
                        db.Users.Add(user);
                        db.SaveChanges();
                        MessageBox.Show("Регистарция прошла успешно");                   
                    }
                }
            }
        }
    }
}
