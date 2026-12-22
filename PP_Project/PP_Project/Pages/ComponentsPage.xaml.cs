using PP_Project.AppData;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PP_Project.Pages
{
    public partial class ComponentsPage : Page
    {
        public ComponentsPage()
        {
            InitializeComponent();
            LoadComponents();
            UserStops();
        }

        private void UserStops()
        {
            if (Connect.CurrentUser?.UserRole == "оператор" || (Connect.CurrentUser?.UserRole == "мастер"))
            {
                AddComponentBtn.Visibility = Visibility.Collapsed;
                var actionsColumn = ComponentsGrid.Columns.FirstOrDefault(c => c.Header?.ToString() == "Действия");
                if (actionsColumn != null)
                    actionsColumn.Visibility = Visibility.Collapsed;
            }

        }
        private void LoadComponents()
        {
            var query = Connect.context.Components.Include("Warehouses").AsQueryable();

            string searchText = SearchBox.Text.Trim();
            if (!string.IsNullOrEmpty(searchText))
            {
                query = query.Where(c => c.ComponentName.Contains(searchText) || c.PartNumber.Contains(searchText));
            }

            ComponentsGrid.ItemsSource = query.OrderBy(c => c.ComponentName).ToList();
        }
        private void ExportBtn_Click(object sender, RoutedEventArgs e)
        {
            var components = ComponentsGrid.ItemsSource as IEnumerable<Components>;
            if (components == null)
            {
                LoadComponents();
                components = ComponentsGrid.ItemsSource as IEnumerable<Components>;
            }
            AppData.ExcelExportHelper.ExportComponents(components);
        }
        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => LoadComponents();
        private void RefreshBtn_Click(object sender, RoutedEventArgs e) => LoadComponents();

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadComponents();
        }

        private void AddComponentBtn_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddEditComponentPage());
        }

        private void EditComponent_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var component = button?.Tag as Components;
            if (component != null)
                Nav.MainFrame.Navigate(new AddEditComponentPage(component));
        }

        private void DeleteComponent_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var component = button?.Tag as Components;
            if (component == null) return;

            if (MessageBox.Show($"Удалить компонент \"{component.ComponentName}\"?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                // Проверяем, используется ли компонент в каких-либо котлах
                bool isUsed = Connect.context.BoilerComponents.Any(bc => bc.ID_Component == component.ID_Component);
                if (isUsed)
                {
                    MessageBox.Show("Невозможно удалить компонент, так как он используется в составе котлов!",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                Connect.context.Components.Remove(component);
                Connect.context.SaveChanges();
                LoadComponents();
                MessageBox.Show("Компонент удалён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}