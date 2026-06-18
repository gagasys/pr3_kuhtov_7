using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace zd3_7
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Используем 2 вида коллекций: List<T> и HashSet<T>
        private List<Cable> _cables;
        private HashSet<Cable> _cableSet; // для демонстрации второй коллекции

        public MainWindow()
        {
            InitializeComponent();
            _cables = new List<Cable>();
            _cableSet = new HashSet<Cable>();
            UpdateStatus();
        }

        private void BtnAddCable_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверка ввода
                if (string.IsNullOrWhiteSpace(txtType.Text) ||
                    string.IsNullOrWhiteSpace(txtCoreCount.Text) ||
                    string.IsNullOrWhiteSpace(txtDiameter.Text) ||
                    string.IsNullOrWhiteSpace(txtManufacturer.Text) ||
                    string.IsNullOrWhiteSpace(txtLength.Text))
                {
                    MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int coreCount = int.Parse(txtCoreCount.Text);
                double diameter = double.Parse(txtDiameter.Text);
                double length = double.Parse(txtLength.Text);

                var cable = new Cable(txtType.Text, coreCount, diameter, txtManufacturer.Text, length);

                // Использование метода добавления с перегрузкой 1
                if (Cable.AddCable(ref _cables, cable))
                {
                    _cableSet.Add(cable); // добавляем во вторую коллекцию
                    ClearCableFields();
                    RefreshLists();
                    UpdateStatus();
                    txtStatus.Text = $"Кабель добавлен. Всего: {_cables.Count}";
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Неверный формат числовых данных!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAddShieldedCable_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверка ввода
                if (string.IsNullOrWhiteSpace(txtShieldedType.Text) ||
                    string.IsNullOrWhiteSpace(txtShieldedCoreCount.Text) ||
                    string.IsNullOrWhiteSpace(txtShieldedDiameter.Text) ||
                    string.IsNullOrWhiteSpace(txtShieldedManufacturer.Text) ||
                    string.IsNullOrWhiteSpace(txtShieldedLength.Text) ||
                    string.IsNullOrWhiteSpace(txtBraidMaterial.Text) ||
                    string.IsNullOrWhiteSpace(txtShieldingEffectiveness.Text))
                {
                    MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int coreCount = int.Parse(txtShieldedCoreCount.Text);
                double diameter = double.Parse(txtShieldedDiameter.Text);
                double length = double.Parse(txtShieldedLength.Text);
                double effectiveness = double.Parse(txtShieldingEffectiveness.Text);
                bool hasBraid = chkHasBraid.IsChecked ?? false;

                var shieldedCable = new ShieldedCable(
                    txtShieldedType.Text, coreCount, diameter,
                    txtShieldedManufacturer.Text, length,
                    hasBraid, txtBraidMaterial.Text, effectiveness);

                // Использование метода добавления с перегрузкой 2
                if (Cable.AddCable(ref _cables, shieldedCable.Type, shieldedCable.CoreCount,
                                   shieldedCable.Diameter, shieldedCable.Manufacter, shieldedCable.Length))
                {
                    // Заменяем последний добавленный элемент на shieldedCable
                    _cables[_cables.Count - 1] = shieldedCable;
                    _cableSet.Add(shieldedCable);
                    ClearShieldedFields();
                    RefreshLists();
                    UpdateStatus();
                    txtStatus.Text = $"Экранированный кабель добавлен. Всего: {_cables.Count}";
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Неверный формат числовых данных!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnRemoveSelected_Click(object sender, RoutedEventArgs e)
        {
            if (lstCables.SelectedItem == null && lstShieldedCables.SelectedItem == null)
            {
                MessageBox.Show("Выберите элемент для удаления!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            Cable selected = null;

            if (lstCables.SelectedItem != null)
                selected = lstCables.SelectedItem as Cable;
            else if (lstShieldedCables.SelectedItem != null)
                selected = lstShieldedCables.SelectedItem as Cable;

            if (selected != null)
            {
                // Использование метода удаления с перегрузкой 1
                if (Cable.RemoveCable(ref _cables, selected))
                {
                    _cableSet.Remove(selected);
                    RefreshLists();
                    UpdateStatus();
                    txtStatus.Text = $"Кабель удален. Осталось: {_cables.Count}";
                }
            }
        }

        private void BtnClearAll_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Удалить все кабели?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _cables.Clear();
                _cableSet.Clear();
                RefreshLists();
                UpdateStatus();
                txtStatus.Text = "Все кабели удалены";
            }
        }

        private void BtnSortByQuality_Click(object sender, RoutedEventArgs e)
        {
            // Использование LINQ для сортировки
            var sorted = _cables.OrderBy(c => c.CalculateQuality()).ToList();
            _cables = sorted;

            // Обновление HashSet (т.к. HashSet неупорядочен, пересоздаем)
            _cableSet = new HashSet<Cable>(_cables);

            RefreshLists();
            txtStatus.Text = "Отсортировано по качеству (возрастание)";
        }

        private void BtnFilterShielded_Click(object sender, RoutedEventArgs e)
        {
            // Использование LINQ для фильтрации с проверкой типа
            var shielded = _cables.OfType<ShieldedCable>().ToList();

            if (shielded.Any())
            {
                lstCables.ItemsSource = shielded;
                lstShieldedCables.ItemsSource = null;
                txtStatus.Text = $"Показано {shielded.Count} экранированных кабелей";

                // Использование HashSet для демонстрации
                var shieldedSet = new HashSet<ShieldedCable>(shielded);
                txtStatus.Text += $", в HashSet: {shieldedSet.Count}";
            }
            else
            {
                MessageBox.Show("Экранированные кабели не найдены!", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                ShowAllCables();
            }
        }

        private void BtnShowAll_Click(object sender, RoutedEventArgs e)
        {
            ShowAllCables();
            txtStatus.Text = "Показаны все кабели";
        }

        private void ShowAllCables()
        {
            RefreshLists();
        }

        private void RefreshLists()
        {
            lstCables.ItemsSource = null;
            lstShieldedCables.ItemsSource = null;

            // Показываем все кабели в первом списке
            lstCables.ItemsSource = _cables;

            // Во втором списке показываем только экранированные кабели (демонстрация LINQ)
            var shielded = _cables.OfType<ShieldedCable>().ToList();
            lstShieldedCables.ItemsSource = shielded.Any() ? shielded : null;
        }

        private void UpdateStatus()
        {
            // Использование LINQ для подсчета
            var cableCount = _cables.Count;
            var shieldedCount = _cables.OfType<ShieldedCable>().Count();

            txtStatus.Text = $"Всего кабелей: {cableCount}, из них экранированных: {shieldedCount}";
        }

        private void ClearCableFields()
        {
            txtType.Clear();
            txtCoreCount.Clear();
            txtDiameter.Clear();
            txtManufacturer.Clear();
            txtLength.Clear();
        }

        private void ClearShieldedFields()
        {
            txtShieldedType.Clear();
            txtShieldedCoreCount.Clear();
            txtShieldedDiameter.Clear();
            txtShieldedManufacturer.Clear();
            txtShieldedLength.Clear();
            txtBraidMaterial.Clear();
            txtShieldingEffectiveness.Clear();
            chkHasBraid.IsChecked = false;
        }
    }
}
