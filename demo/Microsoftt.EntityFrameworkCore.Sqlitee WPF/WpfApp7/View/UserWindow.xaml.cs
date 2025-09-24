using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using WpfApp7.Data;
using WpfApp7.Model;
using static System.Reflection.Metadata.BlobBuilder;

namespace WpfApp7.View
{
    public partial class UserWindow : Window
    {
        private ApplicationContext context;

        private User currentUser;
        public ObservableCollection<Request> Requests { get; set; }
        public Request SelectesViewItem { get; set; }
        public UserWindow(User currUser, ApplicationContext context)
        {
            context = new ApplicationContext();
            InitializeComponent();

            this.context = context;
            this.currentUser = currUser;

            DataContext = this;
            Requests = context.Requests.Local.ToObservableCollection();
        }

        private void AddRequest_Button_Click(object sender, RoutedEventArgs e)
        {
            AddRequestWindow addRequestWindow = new AddRequestWindow();

            addRequestWindow.ShowDialog();

            if (addRequestWindow.DialogResult == true)
            {
                context.Requests.Add(addRequestWindow.NewRequest);
                context.SaveChanges();
            }
        }

        private void EditRequest_Button_Click(object sender, RoutedEventArgs e)
        {
            Request selectedRequest = (Request)ListViewRequest.SelectedItem;
            EditRequestWindow editRequest = new EditRequestWindow(selectedRequest);

            editRequest.ShowDialog();

            if(editRequest.DialogResult == true)
            {
                selectedRequest.Article = editRequest.NewRequest.Article;
                selectedRequest.Type = editRequest.NewRequest.Type;
                selectedRequest.Description = editRequest.NewRequest.Description;
                selectedRequest.IssueDate = editRequest.NewRequest.IssueDate;
                selectedRequest.Status = editRequest.NewRequest.Status;

                context.Entry(selectedRequest).State = EntityState.Modified;
                context.Update(selectedRequest);
                context.SaveChanges();
                ListViewRequest.Items.Refresh();
            }
            else
            {
                MessageBox.Show("Необходимо выбрать заявку для редактирования");
            }
        }

        private void RemoveRequest_Button_Click(object sender, RoutedEventArgs e)
        {
            if (ListViewRequest.SelectedIndex != -1)
            {
                context.Requests.Remove((Request)ListViewRequest.SelectedItem);
                context.SaveChanges();
                MessageBox.Show("Заявка успешно удалена");
            }
            else
            {
                MessageBox.Show("Необходимо выбрать заявку для удаления");
            }
        }

        private void AddUserToRequest_Button_Click(object sender, RoutedEventArgs e)
        {
            if (SelectesViewItem != null)
            {
                AddUserToRequestWindow userToItem = new AddUserToRequestWindow(context.Users.ToList());

                userToItem.ShowDialog();

                if (userToItem.DialogResult == true)
                {
                    SelectesViewItem.User = userToItem.SelectUser;
                    context.Requests.Update(SelectesViewItem);
                    context.SaveChanges();
                    ListViewRequest.Items.Refresh();
                }
            }
            else
            {
                MessageBox.Show("Необходимо выбрать заявку для назначения к ней пользователя");
            }
        }

        private void RemoveUserFromRequest_Button_Click(object sender, RoutedEventArgs e)
        {
            if (ListViewRequest.SelectedItem is Request selectedRequest)
            {

                selectedRequest.User = null;
                context.SaveChanges();
                ListViewRequest.Items.Refresh();
                MessageBox.Show("Пользователь успешно откреплён от заявки");
            }
            else
            {
                MessageBox.Show("Необходимо выбрать заявку для открепления пользователя");
            }
        }

    }
}
