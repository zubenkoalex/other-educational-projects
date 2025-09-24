using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using laba_paul8.Data;
using laba_paul8.Windows;

namespace laba_paul8
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ApplicationContext context;
        public MainWindow()
        {
            LogWindow logWindow = new LogWindow(context);
            logWindow.ShowDialog();

            if (logWindow.DialogResult==true)
            {
                InitializeComponent();
            }
            else 
                this.Close();
        }
    }
}