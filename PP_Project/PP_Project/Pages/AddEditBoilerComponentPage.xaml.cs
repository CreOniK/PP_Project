using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using PP_Project.AppData;

namespace PP_Project.Pages
{
    public partial class AddEditBoilerComponentPage : Page
    {
        private Boilers _boiler;
        private BoilerComponents _editingComponent;

        public AddEditBoilerComponentPage(Boilers boiler)
        {
            InitializeComponent();
            _boiler = boiler;
            TitleBlock.Text = $"➕ Добавление компонента для {boiler.SerialNumber}";
            LoadComponents();
        }

        public AddEditBoilerComponentPage(Boilers boiler, BoilerComponents component) : this(boiler)
        {
            _editingComponent = component;
            TitleBlock.Text = $"✏️ Редактирование компонента для {boiler.SerialNumber}";
            LoadComponentData();
        }

        private void LoadComponents() => ComponentBox.ItemsSource = Connect.context.Components.ToList();

        private void LoadComponentData()
        {
            if (_editingComponent == null) return;
            ComponentBox.SelectedItem = Connect.context.Components.FirstOrDefault(c => c.ID_Component == _editingComponent.ID_Component);
            RequiredQuantityBox.Text = _editingComponent.RequiredQuantity.ToString();
            ActualUsedBox.Text = _editingComponent.ActualUsed.ToString();
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (ComponentBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите компонент!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!decimal.TryParse(RequiredQuantityBox.Text, out decimal required))
            {
                MessageBox.Show("Введите корректное количество!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            decimal.TryParse(ActualUsedBox.Text, out decimal actual);

            if (_editingComponent == null)
            {
                var newComp = new BoilerComponents
                {
                    ID_Boiler = _boiler.ID_Boiler,
                    ID_Component = ((Components)ComponentBox.SelectedItem).ID_Component,
                    RequiredQuantity = required,
                    ActualUsed = actual
                };
                Connect.context.BoilerComponents.Add(newComp);
            }
            else
            {
                _editingComponent.ID_Component = ((Components)ComponentBox.SelectedItem).ID_Component;
                _editingComponent.RequiredQuantity = required;
                _editingComponent.ActualUsed = actual;
            }
            Connect.context.SaveChanges();
            MessageBox.Show("Данные сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            Nav.MainFrame.GoBack();
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e) => Nav.MainFrame.GoBack();
    }
}