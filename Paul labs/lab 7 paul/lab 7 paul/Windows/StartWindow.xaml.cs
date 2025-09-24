using System.Collections.ObjectModel;
using System.Windows;
using lab_7_paul.Data;
using lab_7_paul.Model;
using lab_7_paul.Windows;

namespace lab_7_paul.Windows
{
    /// <summary>
    /// Логика взаимодействия для StartWindow.xaml
    /// </summary>
    public partial class StartWindow : Window
    {
        private ApplicationContext context { get; set; }
        public ObservableCollection<Equipment> Equipment { get; set; }
        public Equipment SelectesViewEqipment { get; set; }
        public StartWindow()
        {
            InitializeComponent();

            context = new ApplicationContext();
            DataContext = this;

            Equipment = context.Equipment.Local.ToObservableCollection();

        }

        private void Add_eqip_Click(object sender, RoutedEventArgs e)
        {
            AddNewEqip addNewEqip = new AddNewEqip();

            addNewEqip.ShowDialog();

            if (addNewEqip.DialogResult == true)
            {
                context.Equipment.Add(addNewEqip.NewEqip);
                context.SaveChanges();
            }
        }
        private void Binding_master_Click(object sender, RoutedEventArgs e)
        {
            if (SelectesViewEqipment != null)
            {
                BindingMaster bindingMaster = new BindingMaster(context.Master.ToList());

                bindingMaster.ShowDialog();

                if (bindingMaster.DialogResult == true)
                {
                    SelectesViewEqipment.Master = bindingMaster.SelectMaster;
                    context.Equipment.Update(SelectesViewEqipment);
                    context.SaveChanges();
                    bb.Items.Refresh();
                }
            }
            else
            {
                MessageBox.Show("не выбрано оборудование");
            }
        }
        private void Remove_eqip_Click(object sender, RoutedEventArgs e)
        {
            if (SelectesViewEqipment != null)
            {
                context.Remove(SelectesViewEqipment);
                context.SaveChanges();
            }
            else
            {
                MessageBox.Show("не выбран удаляемый объект");
            }
        }
    }
}
