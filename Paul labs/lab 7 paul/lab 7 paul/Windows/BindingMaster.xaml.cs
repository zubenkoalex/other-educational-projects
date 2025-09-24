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
using lab_7_paul.Data;
using lab_7_paul.Model;

namespace lab_7_paul.Windows
{
    /// <summary>
    /// Логика взаимодействия для BindingMaster.xaml
    /// </summary>
    public partial class BindingMaster : Window
    {
        //private ApplicationContext context;
        public List<Master> Masters { get; set; }
        public Master SelectMaster { get; set; }
        public BindingMaster(List<Master> masters)
        {
            InitializeComponent();
            DataContext = this;
            //ApplicationContext context = new ApplicationContext();
            //Masters = context.Master.ToList();
            MasterBox.ItemsSource = masters;
        }
        private void Add_Click(object sender, RoutedEventArgs e)
        {

            if (MasterBox.SelectedItem != null)
            {
                SelectMaster = (Master)MasterBox.SelectedItem;
                DialogResult = true;
                return;
            }
            else
            {
                MessageBox.Show("Пользователь не выбран");
            }
        }

        private void Cloce_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
    
}

