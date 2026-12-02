using System;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using BikeDrive.WPF.Models;
using BikeDrive.WPF.Services;

namespace BikeDrive.WPF.Views
{
    public partial class ProductsWindow : Window
    {
        public bool IsAdmin { get; set; } = false;

        public ProductsWindow(User user)
        {
            InitializeComponent();

            // Приводим роль к нижнему регистру и убираем пробелы на всякий случай
            string role = (user?.Role ?? "guest").Trim().ToLower();
            Title = $"Список товаров — {role}";
            TbUser.Text = user?.FullName ?? "Гость";

            // Проверка для МЕНЕДЖЕРА и АДМИНА (и на англ, и на рус)
            bool isManager = role.Contains("manager") || role.Contains("менеджер");
            bool isAdmin = role.Contains("admin") || role.Contains("администратор");

            if (isManager || isAdmin)
            {
                SearchPanel.Visibility = Visibility.Visible;
            }

            // Проверка для АДМИНА
            if (isAdmin)
            {
                BtnAdd.Visibility = Visibility.Visible;
                IsAdmin = true; // Включает кнопки в карточках через XAML
            }

            DataContext = this;
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                string sort = (CbSort.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "name";
                ProductsList.ItemsSource = ProductService.Load(TbSearch.Text, sort);

                // Принудительно показываем кнопки CRUD в карточках, если мы админ
                // (Это обходит баги привязок WPF)
                if (IsAdmin)
                {
                    Dispatcher.BeginInvoke(new Action(() =>
                    {
                        foreach (var item in FindVisualChildren<StackPanel>(ProductsList))
                        {
                            // Ищем панель с нашими кнопками
                            if (item.Children.Count == 2 && item.Children[0] is Button btn && btn.Content?.ToString() == "Изменить")
                            {
                                item.Visibility = Visibility.Visible;
                            }
                        }
                    }), System.Windows.Threading.DispatcherPriority.Loaded);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров.\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public static System.Collections.Generic.IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj != null)
            {
                for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
                {
                    DependencyObject child = VisualTreeHelper.GetChild(depObj, i);
                    if (child != null && child is T)
                        yield return (T)child;

                    foreach (T childOfChild in FindVisualChildren<T>(child))
                        yield return childOfChild;
                }
            }
        }

        private void OnSearch(object sender, RoutedEventArgs e) => LoadProducts();

        private void OnAdd(object sender, RoutedEventArgs e)
        {
            if (new ProductFormWindow(null).ShowDialog() == true) LoadProducts();
        }

        private void OnEdit(object sender, RoutedEventArgs e)
        {
            var p = (Product)((Button)sender).Tag;
            if (new ProductFormWindow(p).ShowDialog() == true) LoadProducts();
        }

        private void OnDelete(object sender, RoutedEventArgs e)
        {
            var p = (Product)((Button)sender).Tag;
            if (MessageBox.Show($"Удалить товар «{p.Name}»?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
            try
            {
                ProductService.Delete(p.Id);
                LoadProducts();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("Товар нельзя удалить: он используется в заказах.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить.\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnLogout(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }
    }
}