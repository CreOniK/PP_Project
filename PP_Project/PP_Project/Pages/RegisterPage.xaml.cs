using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using PP_Project.AppData;

namespace PP_Project.Pages
{
    public partial class RegisterPage : Page
    {
        public RegisterPage()
        {
            InitializeComponent();
        }

        private void RegisterBtn_Click(object sender, RoutedEventArgs e)
        {
            // Проверка заполнения
            if (string.IsNullOrWhiteSpace(FullNameBox.Text))
            {
                MessageBox.Show("Введите полное имя!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(LoginBox.Text))
            {
                MessageBox.Show("Введите логин!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrEmpty(PasswordBox.Password))
            {
                MessageBox.Show("Введите пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (PasswordBox.Password != ConfirmPasswordBox.Password)
            {
                MessageBox.Show("Пароли не совпадают!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (PasswordBox.Password.Length < 4)
            {
                MessageBox.Show("Пароль должен быть не менее 4 символов!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Создание объекта сотрудника
            var employee = new Employees
            {
                FullName = FullNameBox.Text.Trim(),
                Position = PositionBox.Text.Trim(),
                Profession = (ProfessionBox.SelectedItem as ComboBoxItem)?.Content.ToString(),
                Logins = LoginBox.Text.Trim(),
                UserRole = "оператор"
            };

            // Регистрация
            if (Connect.RegisterEmployee(employee, PasswordBox.Password))
            {
                MessageBox.Show("Регистрация успешна! Теперь вы можете войти.", "Успех",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                Nav.MainFrame.Navigate(new LoginPages());
            }
            else
            {
                // Если регистрация не удалась, показываем конкретную причину
                if (Connect.IsUserExists(LoginBox.Text.Trim()))
                    MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка",
                                    MessageBoxButton.OK, MessageBoxImage.Error);
                else
                    MessageBox.Show("Ошибка при регистрации. Проверьте введённые данные и попробуйте снова.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new LoginPages());
        }
    }
}