using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using PP_Project.AppData;

namespace PP_Project.Pages
{
    public partial class AssemblyLogPages : Page
    {
        public AssemblyLogPages()
        {
            InitializeComponent();
            LoadBoilers();
            LoadLogs();
            UserStops();
        }

        private void UserStops()
        {
            if (Connect.CurrentUser?.UserRole == "оператор")
            {
                AddLogBtn.Visibility = Visibility.Collapsed;
                var actionsColumn = AssemblyGrid.Columns.FirstOrDefault(c => c.Header?.ToString() == "Действия");
                if (actionsColumn != null)
                    actionsColumn.Visibility = Visibility.Collapsed;
            }

        }
        private void LoadBoilers()
        {
            var boilers = Connect.context.Boilers.ToList();
            boilers.Insert(0, new Boilers { SerialNumber = "Все котлы", ID_Boiler = 0 });
            BoilerFilter.ItemsSource = boilers;
            BoilerFilter.SelectedIndex = 0;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadBoilers();  // обновить список котлов (на случай добавления новых)
            LoadLogs();     // обновить записи журнала
        }
        private void ExportBtn_Click(object sender, RoutedEventArgs e)
        {
            var logs = AssemblyGrid.ItemsSource as IEnumerable<AssemblyLog>;
            if (logs == null)
            {
                LoadLogs();
                logs = AssemblyGrid.ItemsSource as IEnumerable<AssemblyLog>;
            }
            AppData.ExcelExportHelper.ExportAssemblyLogs(logs);
        }
        private void LoadLogs()
        {
            var query = Connect.context.AssemblyLog
                .Include("Boilers")
                .AsQueryable();

            if (BoilerFilter.SelectedItem is Boilers selected && selected.ID_Boiler != 0)
                query = query.Where(l => l.ID_Boiler == selected.ID_Boiler);
            if (DefectsOnly.IsChecked == true)
                query = query.Where(l => l.IsDefect == true);

            var logs = query.OrderByDescending(l => l.ActualDateTime).ToList();
            AssemblyGrid.ItemsSource = logs; // теперь в logs есть CurrentStatus
        }

        private void BoilerFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadLogs();
        private void Filter_Changed(object sender, RoutedEventArgs e) => LoadLogs();

        private void AddLogBtn_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddEditAssemblyLogPage());
        }

        private void EditLog_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            dynamic log = button?.Tag;
            if (log != null)
            {
                // Ищем оригинальный объект AssemblyLog по ID
                var original = Connect.context.AssemblyLog.Find(log.ID_Log);
                if (original != null)
                    Nav.MainFrame.Navigate(new AddEditAssemblyLogPage(original));
            }
        }
    }
}