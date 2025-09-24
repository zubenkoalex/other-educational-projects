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
using System.Xml.Linq;
using lab_7_paul.Model;

namespace lab_7_paul.Windows
{
    /// <summary>
    /// Логика взаимодействия для AddNewEqip.xaml
    /// </summary>
    public partial class AddNewEqip : Window
    {
        public Equipment NewEqip { get; set; }
        public AddNewEqip()
        {
            InitializeComponent();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(boxName.Text) && !string.IsNullOrEmpty(boxDescription.Text)
                && !string.IsNullOrEmpty(boxnumber.Text) && !string.IsNullOrEmpty(boxModel.Text)&&(!string.IsNullOrEmpty(boxClient.Text)))// проверка пустых полей
            {
                NewEqip = new()
                {
                    Id = Convert.ToInt32(boxID.Text),
                    Description = boxDescription.Text,
                    Dateadd = DateTime.Now,
                    Type = Types.Кардиограф,
                    Status = Status.Новая,
                    Models = boxModel.Text,
                    Client= boxClient.Text,
                    NumberPhone = boxnumber.Text,
                };
                DialogResult = true;
                return;
            }
            else
            {
                MessageBox.Show("не все поля заполнены");
            }
        }

        private void Cloce_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
