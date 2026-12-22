using PP_Project.AppData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PP_Project.Pages
{
    public partial class BoilersPage : Page
    {
        public BoilersPage()
        {
            InitializeComponent();
            LoadBoilers();
            UserStops();
        }

        private void UserStops()
        {
            if (Connect.CurrentUser?.UserRole == "оператор")
            {
                AddBoilerBtn.Visibility = Visibility.Collapsed;
                // Находим колонку действий по имени и скрываем
                var actionsColumn = BoilersGrid.Columns.FirstOrDefault(c => c.Header?.ToString() == "Действия");
                if (actionsColumn != null)
                    actionsColumn.Visibility = Visibility.Collapsed;
            }
            if (Connect.CurrentUser?.UserRole == "мастер")
            {
                AddBoilerBtn.Visibility = Visibility.Collapsed;
            }
        }

        private void ExportBtn_Click(object sender, RoutedEventArgs e)
        {
            var selectedBoilers = BoilersGrid.SelectedItems.Cast<Boilers>().ToList();

            if (!selectedBoilers.Any())
            {
                var result = MessageBox.Show("Ни один котёл не выделен. Экспортировать все котлы?",
                    "Экспорт", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    var allBoilers = BoilersGrid.ItemsSource as IEnumerable<Boilers>;
                    if (allBoilers == null)
                    {
                        LoadBoilers();
                        allBoilers = BoilersGrid.ItemsSource as IEnumerable<Boilers>;
                    }
                    AppData.ExcelExportHelper.ExportBoilersWithComponents(allBoilers);
                }
                return;
            }

            AppData.ExcelExportHelper.ExportBoilersWithComponents(selectedBoilers);
        }

        private void LoadBoilers()
        {
            var query = Connect.context.Boilers.Include("BoilerModels").AsQueryable();

            string filterText = ModelFilterBox.Text.Trim();
            if (!string.IsNullOrEmpty(filterText))
            {
                query = query.Where(b => b.BoilerModels.ModelName.Contains(filterText));
            }

            BoilersGrid.ItemsSource = query.ToList();
        }

        private void ModelFilterBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadBoilers();
        }

        private void RefreshBtn_Click(object sender, RoutedEventArgs e)
        {
            LoadBoilers();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadBoilers();  // обновить список котлов (на случай добавления новых)
        }

        private void AddBoilerBtn_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddEditBoilerPages());
        }

        private void EditBoilerBtn_Click(object sender, RoutedEventArgs e)
        {
            var boiler = (sender as Button)?.Tag as Boilers;
            if (boiler != null)
                Nav.MainFrame.Navigate(new AddEditBoilerPages(boiler));
        }

        private void DeleteBoilerBtn_Click(object sender, RoutedEventArgs e)
        {
            var boiler = (sender as Button)?.Tag as Boilers;
            if (boiler == null) return;
            if (MessageBox.Show($"Удалить котёл {boiler.SerialNumber}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                Connect.context.Boilers.Remove(boiler);
                Connect.context.SaveChanges();
                LoadBoilers();
                MessageBox.Show("Котёл удалён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void ShowComponentsBtn_Click(object sender, RoutedEventArgs e)
        {
            var boiler = (sender as Button)?.Tag as Boilers;
            if (boiler != null)
                Nav.MainFrame.Navigate(new BoilerComponentsPage(boiler));
        }
    }
}