using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using PP_Project.AppData;

namespace PP_Project.Pages
{
    public partial class AddEditBoilerPages : Page
    {
        private Boilers _editingBoiler;

        public AddEditBoilerPages()
        {
            InitializeComponent();
            TitleBlock.Text = "➕ Добавление котла";
        }

        public AddEditBoilerPages(Boilers boiler) : this()
        {
            _editingBoiler = boiler;
            TitleBlock.Text = "✏️ Редактирование котла";
            LoadBoilerData();
        }

        private void LoadBoilerData()
        {
            if (_editingBoiler == null) return;
            SerialNumberBox.Text = _editingBoiler.SerialNumber;
            var model = Connect.context.BoilerModels.FirstOrDefault(m => m.ID_Model == _editingBoiler.ID_Model);
            ModelNameBox.Text = model?.ModelName ?? "";
            StartDatePicker.SelectedDate = _editingBoiler.StartDate;
            // Статус не загружается, будет "в работе" по умолчанию, но при редактировании сохраняем существующий статус
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SerialNumberBox.Text))
            {
                MessageBox.Show("Введите заводской номер!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(ModelNameBox.Text))
            {
                MessageBox.Show("Введите модель котла!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string modelName = ModelNameBox.Text.Trim();
            var model = Connect.context.BoilerModels.FirstOrDefault(m => m.ModelName == modelName);
            if (model == null)
            {
                model = new BoilerModels
                {
                    ModelName = modelName,
                    PowerKW = null,
                    BoilerType = null
                };
                Connect.context.BoilerModels.Add(model);
                Connect.context.SaveChanges();
            }

            if (_editingBoiler == null)
            {
                var newBoiler = new Boilers
                {
                    SerialNumber = SerialNumberBox.Text.Trim(),
                    ID_Model = model.ID_Model,
                    StartDate = StartDatePicker.SelectedDate ?? DateTime.Today,
                    ID_Master = null
                };
                Connect.context.Boilers.Add(newBoiler);
            }
            else
            {
                _editingBoiler.SerialNumber = SerialNumberBox.Text.Trim();
                _editingBoiler.ID_Model = model.ID_Model;
                _editingBoiler.StartDate = StartDatePicker.SelectedDate ?? DateTime.Today;
                // Статус не меняем, оставляем как был
                _editingBoiler.ID_Master = null;
            }

            Connect.context.SaveChanges();
            MessageBox.Show("Данные сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            Nav.MainFrame.GoBack();
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e) => Nav.MainFrame.GoBack();
    }
}