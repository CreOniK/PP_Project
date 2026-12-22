using System.Linq;
using System.Windows;
using System.Windows.Controls;
using PP_Project.AppData;

namespace PP_Project.Pages
{
    public partial class BoilerComponentsPage : Page
    {
        private Boilers _boiler;

        public BoilerComponentsPage(Boilers boiler)
        {
            InitializeComponent();
            _boiler = boiler;
            TitleBlock.Text = $"📋 Состав котла: {boiler.SerialNumber}";
            BoilerModel.Text = boiler.BoilerModels?.ModelName ?? "—";

            LoadComponents();
        }

        private void LoadComponents()
        {
            var components = Connect.context.BoilerComponents
                .Include("Components")
                .Where(bc => bc.ID_Boiler == _boiler.ID_Boiler)
                .ToList();
            ComponentsGrid.ItemsSource = components;
        }

        private void AddComponentBtn_Click(object sender, RoutedEventArgs e)
            => Nav.MainFrame.Navigate(new AddEditBoilerComponentPage(_boiler));

        // Имя метода совпадает с тем, что в XAML (без "Btn")
        private void EditComponent_Click(object sender, RoutedEventArgs e)
        {
            var component = (sender as Button)?.Tag as BoilerComponents;
            if (component != null)
                Nav.MainFrame.Navigate(new AddEditBoilerComponentPage(_boiler, component));
        }

        // Имя метода совпадает с тем, что в XAML (без "Btn")
        private void DeleteComponent_Click(object sender, RoutedEventArgs e)
        {
            var component = (sender as Button)?.Tag as BoilerComponents;
            if (component == null) return;
            if (MessageBox.Show("Удалить компонент из состава котла?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                Connect.context.BoilerComponents.Remove(component);
                Connect.context.SaveChanges();
                LoadComponents();
            }
        }
    }
}