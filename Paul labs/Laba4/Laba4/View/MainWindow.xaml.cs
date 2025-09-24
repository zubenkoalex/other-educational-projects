using Laba4.Data;
using Laba4.Models;
using Laba4.View.Authorization;
using Microsoft.EntityFrameworkCore.Diagnostics;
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

namespace Laba4
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {

            AuthorizationWindow authorizationWindow = new AuthorizationWindow();

            authorizationWindow.ShowDialog();

            if (authorizationWindow.DialogResult == false)
            {
                Close();
                return;
            }

            InitializeComponent();
        }

    }
}