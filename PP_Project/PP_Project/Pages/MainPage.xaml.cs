using System.Windows;
using System.Windows.Controls;
using PP_Project.AppData;

namespace PP_Project.Pages
{
    public partial class MainPage : Page
    {
        public string UserInfo => Connect.CurrentUser != null ? $"{Connect.CurrentUser.FullName} ({Connect.CurrentUser.UserRole})" : "Не авторизован";

        public MainPage()
        {
            InitializeComponent();
            DataContext = this;
            if (Connect.CurrentUser != null && Connect.CurrentUser.UserRole == "админ")
                UsersBtn.Visibility = Visibility.Visible;
            ContentFrame.Navigate(new BoilersPage());
        }

        private void BoilersBtn_Click(object sender, RoutedEventArgs e) => ContentFrame.Navigate(new BoilersPage());
        private void ComponentsBtn_Click(object sender, RoutedEventArgs e) => ContentFrame.Navigate(new ComponentsPage());
        private void AssemblyBtn_Click(object sender, RoutedEventArgs e) => ContentFrame.Navigate(new AssemblyLogPages());
        private void UsersBtn_Click(object sender, RoutedEventArgs e) => ContentFrame.Navigate(new UsersPage());

        private void LogoutBtn_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите выйти?", "Выход", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                Connect.CurrentUser = null;
                Nav.MainFrame.Navigate(new LoginPages());
            }
        }
    }
}