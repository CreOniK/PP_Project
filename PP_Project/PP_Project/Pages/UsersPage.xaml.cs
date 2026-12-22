using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using PP_Project.AppData;

namespace PP_Project.Pages
{
    public partial class UsersPage : Page
    {
        public ObservableCollection<string> Roles { get; set; }
        public ObservableCollection<string> Professions { get; set; }

        public UsersPage()
        {
            InitializeComponent();
            Roles = new ObservableCollection<string> { "админ", "мастер", "оператор" };
            Professions = new ObservableCollection<string> { "Сварщик", "Сборщик", "Мастер", "Кладовщик", "Технолог", "Администратор" };
            DataContext = this;
        }

        private void LoadUsers()
        {
            var users = Connect.context.Employees.ToList();
            UsersGrid.ItemsSource = users;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (Connect.CurrentUser?.UserRole != "админ")
            {
                MessageBox.Show("Доступ запрещён!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                Nav.MainFrame.GoBack();
                return;
            }
            LoadUsers();
        }

        private void RefreshBtn_Click(object sender, RoutedEventArgs e)
        {
            LoadUsers();
        }

        private void UsersGrid_RowEditEnding(object sender, DataGridRowEditEndingEventArgs e)
        {
            if (e.EditAction == DataGridEditAction.Commit)
            {
                var user = e.Row.Item as Employees;
                if (user != null)
                {
                    // Проверка уникальности логина (игнорируем текущего пользователя)
                    if (Connect.context.Employees.Any(u => u.Logins == user.Logins && u.ID_Employee != user.ID_Employee))
                    {
                        MessageBox.Show($"Логин '{user.Logins}' уже используется другим пользователем!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        e.Cancel = true;
                        UsersGrid.CancelEdit();
                        LoadUsers(); // перезагружаем таблицу, чтобы восстановить исходные значения
                        return;
                    }
                    Connect.context.SaveChanges();
                }
            }
        }
    }
}