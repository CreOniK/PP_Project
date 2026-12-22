using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using PP_Project.AppData;

namespace PP_Project.Pages
{
    public partial class AddEditComponentPage : Page
    {
        private Components _editingComponent;

        public AddEditComponentPage()
        {
            InitializeComponent();
            TitleBlock.Text = "➕ Добавление компонента";
            LoadWarehouses();
        }

        public AddEditComponentPage(Components component) : this()
        {
            _editingComponent = component;
            TitleBlock.Text = "✏️ Редактирование компонента";
            LoadComponentData();
        }

        private void LoadWarehouses()
        {
            var warehouses = Connect.context.Warehouses.ToList();
            WarehouseBox.ItemsSource = warehouses;
            if (warehouses.Any())
                WarehouseBox.SelectedIndex = 0;
        }

        private void LoadComponentData()
        {
            if (_editingComponent == null) return;

            PartNumberBox.Text = _editingComponent.PartNumber;
            ComponentNameBox.Text = _editingComponent.ComponentName;
            ComponentTypeBox.Text = _editingComponent.ComponentType;
            UnitBox.Text = _editingComponent.Unit;
            CurrentStockBox.Text = _editingComponent.CurrentStock.ToString();
            WarehouseBox.SelectedValue = _editingComponent.ID_Warehouse;
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            // Проверки
            if (string.IsNullOrWhiteSpace(PartNumberBox.Text))
            {
                MessageBox.Show("Введите артикул!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(ComponentNameBox.Text))
            {
                MessageBox.Show("Введите наименование компонента!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(UnitBox.Text))
            {
                MessageBox.Show("Выберите единицу измерения!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!decimal.TryParse(CurrentStockBox.Text, out decimal currentStock))
            {
                MessageBox.Show("Остаток должен быть числом!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int? warehouseId = (WarehouseBox.SelectedItem as Warehouses)?.ID_Warehouse;

            if (_editingComponent == null)
            {
                // Проверка уникальности артикула
                if (Connect.context.Components.Any(c => c.PartNumber == PartNumberBox.Text.Trim()))
                {
                    MessageBox.Show("Компонент с таким артикулом уже существует!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var newComponent = new Components
                {
                    PartNumber = PartNumberBox.Text.Trim(),
                    ComponentName = ComponentNameBox.Text.Trim(),
                    ComponentType = ComponentTypeBox.Text.Trim(),
                    Unit = UnitBox.Text.Trim(),
                    CurrentStock = currentStock,
                    ID_Warehouse = warehouseId
                };
                Connect.context.Components.Add(newComponent);
            }
            else
            {
                // При редактировании проверяем, не занят ли артикул другим компонентом
                if (Connect.context.Components.Any(c => c.PartNumber == PartNumberBox.Text.Trim() && c.ID_Component != _editingComponent.ID_Component))
                {
                    MessageBox.Show("Компонент с таким артикулом уже существует!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                _editingComponent.PartNumber = PartNumberBox.Text.Trim();
                _editingComponent.ComponentName = ComponentNameBox.Text.Trim();
                _editingComponent.ComponentType = ComponentTypeBox.Text.Trim();
                _editingComponent.Unit = UnitBox.Text.Trim();
                _editingComponent.CurrentStock = currentStock;
                _editingComponent.ID_Warehouse = warehouseId;
            }

            Connect.context.SaveChanges();
            MessageBox.Show("Данные сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            Nav.MainFrame.GoBack();
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }
    }
}