using System.Data;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.EntityFrameworkCore;

namespace laba_8
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private UniverContext _context;

        private string _currentTableName;
        public MainWindow()
        {
            InitializeComponent();
            _context = new UniverContext();
            LoadTables();

        }

        private void LoadTables()
        {
            try
            {
                TablesComboBox.ItemsSource = _context.Model.GetEntityTypes()
                    .Select(t => t.GetTableName())
                    .Where(name => !string.IsNullOrEmpty(name))
                    .Distinct()
                    .OrderBy(name => name)
                    .ToList();

                StatusText.Text = $"Загружено таблиц: {TablesComboBox.Items.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки списка таблиц: {ex.Message}");
            }
        }

        private void LoadTableData(string tableName)
        {
            try
            {
                _currentTableName = tableName; // Сохраняем текущее имя таблицы
                using var command = _context.Database.GetDbConnection().CreateCommand();
                command.CommandText = $"SELECT * FROM {tableName}";
                _context.Database.OpenConnection();

                using var reader = command.ExecuteReader();
                var dataTable = new DataTable();
                dataTable.Load(reader);

                DataGrid.ItemsSource = dataTable.DefaultView;
                DataGrid.AutoGenerateColumns = true;
                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        private void DataGrid_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            if (e.PropertyName.Contains('_'))
            {
                e.Column.Header = e.PropertyName.Split('_')[1];
            }

        }

        private void TablesComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TablesComboBox.SelectedItem is string selectedTable)
            {
                LoadTableData(selectedTable);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            if (TablesComboBox.SelectedItem != null)
            {
                LoadTableData(TablesComboBox.SelectedItem.ToString());
            }
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var query = from student in _context.Students
                            join group_ in _context.Grooups on student.Id equals group_.StudentId
                            join special in _context.Specials on group_.Id equals special.GrooupId
                            join facultet in _context.Facultets on special.Id equals facultet.SpecialId
                            join univer in _context.Univers on facultet.Id equals univer.FacultId
                            where student.Fio.Contains(Textbox.Text)
                            select new
                            {
                                Student = student.Fio,
                                Number = student.NumberTicket,
                                Group = group_.NumberGroup,
                                Special = special.TitleSpecial,
                                Facultet = facultet.TitleFacult,
                                Univer = univer.NameUniver,
                                City = univer.City
                            };

                DataGrid.ItemsSource = query.ToList();
                StatusText.Text = $"Найдено {query.Count()} записей";
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Ошибка: {ex.Message}";
                MessageBox.Show($"Произошла ошибка при поиске: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
    }
    
