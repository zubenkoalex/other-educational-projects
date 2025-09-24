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
using semir_6.Data;
using semir_6.Model;
using semir_6.View;

namespace semir_6;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private AplicationContext context;
    public MainWindow()
    {
        InitializeComponent();
        context = new AplicationContext();
        ListViewCourse.ItemsSource = context.Course.Local.ToObservableCollection();
        BoxProfes.ItemsSource = context.Profesor.ToList();
    }

    private void Add_Course(object sender, RoutedEventArgs e)
    {
        AddCourseWindow addCourse = new AddCourseWindow();
        addCourse.ShowDialog();

        if(addCourse.DialogResult == true)
        {
            context.Course.Add(addCourse.Course);
            context.SaveChanges();
            ListViewCourse.Items.Refresh();
        }
    }

    private void Button_ClickPrepod(object sender, RoutedEventArgs e)
    {
        if(BoxProfes.SelectedItem != null && ListViewCourse.SelectedItems != null)
        {
            ((Course)ListViewCourse.SelectedItem).Profesor = (Profesor)BoxProfes.SelectedItem;
            context.SaveChanges();
            ListViewCourse.Items.Refresh();
        }
    }
}