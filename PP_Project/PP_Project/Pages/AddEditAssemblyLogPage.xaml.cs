using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using PP_Project.AppData;

namespace PP_Project.Pages
{
    public partial class AddEditAssemblyLogPage : Page
    {
        private AssemblyLog _editingLog;

        public AddEditAssemblyLogPage()
        {
            InitializeComponent();
            TitleBlock.Text = "➕ Добавление записи в журнал";
            LoadBoilers();
            StatusCombo.SelectedIndex = 0; // по умолчанию "в работе"
        }

        public AddEditAssemblyLogPage(AssemblyLog log) : this()
        {
            _editingLog = log;
            TitleBlock.Text = "✏️ Редактирование записи";
            LoadLogData();
        }

        private void LoadBoilers()
        {
            var boilers = Connect.context.Boilers.ToList();
            BoilerCombo.ItemsSource = boilers;
            if (boilers.Any())
                BoilerCombo.SelectedIndex = 0;
        }

        private void LoadLogData()
        {
            if (_editingLog == null) return;

            BoilerCombo.SelectedValue = _editingLog.ID_Boiler;
            OperationBox.Text = _editingLog.OperationName;
            StandardHoursBox.Text = _editingLog.StandardHours?.ToString() ?? "";
            ActualHoursBox.Text = _editingLog.ActualHours.ToString();
            IsDefectCheck.IsChecked = _editingLog.IsDefect;
            if (_editingLog.IsDefect)
            {
                DefectBorder.Visibility = Visibility.Visible;
                DefectDescriptionBox.Text = _editingLog.DefectDescription;
            }

            if (!string.IsNullOrEmpty(_editingLog.CurrentStatus))
            {
                StatusCombo.SelectedItem = StatusCombo.Items.Cast<ComboBoxItem>()
                    .FirstOrDefault(i => i.Content.ToString() == _editingLog.CurrentStatus);
            }
        }

        private void IsDefectCheck_Checked(object sender, RoutedEventArgs e)
        {
            DefectBorder.Visibility = Visibility.Visible;
        }

        private void IsDefectCheck_Unchecked(object sender, RoutedEventArgs e)
        {
            DefectBorder.Visibility = Visibility.Collapsed;
            DefectDescriptionBox.Text = "";
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (BoilerCombo.SelectedItem == null)
                {
                    MessageBox.Show("Выберите котёл!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(OperationBox.Text))
                {
                    MessageBox.Show("Введите название операции!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (!decimal.TryParse(ActualHoursBox.Text, out decimal actualHours))
                {
                    MessageBox.Show("Введите корректное количество часов!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                decimal? standardHours = null;
                if (!string.IsNullOrWhiteSpace(StandardHoursBox.Text))
                {
                    if (!decimal.TryParse(StandardHoursBox.Text, out decimal sh))
                    {
                        MessageBox.Show("Норма времени должна быть числом!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    standardHours = sh;
                }

                bool isDefect = IsDefectCheck.IsChecked == true;
                string defectDesc = isDefect ? DefectDescriptionBox.Text : null;

                if (isDefect && string.IsNullOrWhiteSpace(defectDesc))
                {
                    MessageBox.Show("Для бракованной операции укажите описание дефекта!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var selectedBoiler = BoilerCombo.SelectedItem as Boilers;
                if (selectedBoiler == null) return;

                string newStatus = (StatusCombo.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "в работе";

                if (_editingLog == null)
                {
                    var newLog = new AssemblyLog
                    {
                        ID_Boiler = selectedBoiler.ID_Boiler,
                        OperationName = OperationBox.Text.Trim(),
                        StandardHours = standardHours,
                        ActualHours = actualHours,
                        ActualDateTime = DateTime.Now,
                        IsDefect = isDefect,
                        DefectDescription = defectDesc,
                        CurrentStatus = newStatus,
                        CreatedAt = DateTime.Now,      // время создания
                        UpdatedAt = null               // при создании пусто
                    };
                    Connect.context.AssemblyLog.Add(newLog);
                }
                else
                {
                    _editingLog.ID_Boiler = selectedBoiler.ID_Boiler;
                    _editingLog.OperationName = OperationBox.Text.Trim();
                    _editingLog.StandardHours = standardHours;
                    _editingLog.ActualHours = actualHours;
                    _editingLog.IsDefect = isDefect;
                    _editingLog.DefectDescription = defectDesc;
                    _editingLog.CurrentStatus = newStatus;
                    _editingLog.UpdatedAt = DateTime.Now; // время последнего изменения
                }

                Connect.context.SaveChanges();
                MessageBox.Show("Запись сохранена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                Nav.MainFrame.GoBack();
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                if (ex.InnerException != null)
                    errorMsg += "\n\n" + ex.InnerException.Message;
                MessageBox.Show($"Ошибка сохранения:\n{errorMsg}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }
    }
}