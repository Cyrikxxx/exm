using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ChudoObuv
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            UserNameTextBlock.Text = AppData.UserFullName;

            // Гость только смотрит каталог: без поиска, фильтра, сортировки и заказа
            if (AppData.IsGuest)
            {
                ToolsPanel.Visibility = Visibility.Collapsed;
                CartButton.Visibility = Visibility.Collapsed;
            }

            try
            {
                List<Category> categories = AppData.Db.Categories.OrderBy(c => c.Name).ToList();
                // Ненастоящая категория-заглушка первой строкой: в базу она не попадает
                categories.Insert(0, new Category { Name = "Все категории" });
                CategoryComboBox.ItemsSource = categories;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить категории из базы данных.\n" + ex.Message,
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            // SelectedIndex задаём в коде, а не в XAML: тогда SelectionChanged сработает, когда все элементы окна уже созданы
            CategoryComboBox.SelectedIndex = 0;
            SortComboBox.SelectedIndex = 0;
            UpdateProducts();
            UpdateCartButton();
        }

        // Поиск, фильтр и сортировка вместе: каждый раз берём все товары и по очереди применяем все три условия
        private void UpdateProducts()
        {
            try
            {
                List<Product> products = AppData.Db.Products.ToList();
                int totalCount = products.Count;

                string search = SearchTextBox.Text.Trim().ToLower();
                if (search != "")
                {
                    products = products.Where(p => p.Name.ToLower().Contains(search)
                                                || p.Description.ToLower().Contains(search)).ToList();
                }

                if (CategoryComboBox.SelectedIndex > 0)
                {
                    Category category = (Category)CategoryComboBox.SelectedItem;
                    products = products.Where(p => p.CategoriesId == category.Id).ToList();
                }

                // Сортируем по цене со скидкой — именно её видит покупатель
                if (SortComboBox.SelectedIndex == 1)
                {
                    products = products.OrderBy(p => p.DiscountPrice).ToList();
                }
                else if (SortComboBox.SelectedIndex == 2)
                {
                    products = products.OrderByDescending(p => p.DiscountPrice).ToList();
                }

                ProductsListBox.ItemsSource = products;
                CountTextBlock.Text = "Показано: " + products.Count + " из " + totalCount;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить товары. Проверьте, что SQL Server запущен.\n" + ex.Message,
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateCartButton()
        {
            CartButton.Content = "Оформить заказ (" + AppData.Cart.Count + ")";
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void FilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void ProductsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Product product = ProductsListBox.SelectedItem as Product;
            if (product == null)
            {
                return;
            }
            // Сбрасываем выделение, чтобы повторный щелчок по той же карточке снова открыл её
            ProductsListBox.SelectedItem = null;

            if (AppData.IsGuest)
            {
                MessageBox.Show("Оформлять заказы могут только авторизованные пользователи.\nНажмите «Выйти» и войдите по своему логину.",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            ProductWindow productWindow = new ProductWindow(product);
            productWindow.Owner = this;
            productWindow.ShowDialog();
            UpdateCartButton();
        }

        private void CartButton_Click(object sender, RoutedEventArgs e)
        {
            if (AppData.Cart.Count == 0)
            {
                MessageBox.Show("В заказе пока нет товаров.\nНажмите на товар в каталоге, выберите размер и количество, затем «Добавить в заказ».",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            CartWindow cartWindow = new CartWindow();
            cartWindow.Owner = this;
            cartWindow.ShowDialog();
            // После оформления остатки изменились — перерисовываем каталог
            UpdateProducts();
            UpdateCartButton();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            if (AppData.Cart.Count > 0)
            {
                MessageBoxResult answer = MessageBox.Show("В заказе есть неоформленные товары. Если выйти, они будут потеряны.\nВыйти?",
                                                          "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (answer != MessageBoxResult.Yes)
                {
                    return;
                }
            }
            AppData.CurrentUser = null;
            AppData.Cart.Clear();
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            Close();
        }
    }
}
