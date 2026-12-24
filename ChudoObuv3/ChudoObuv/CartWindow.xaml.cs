using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ChudoObuv
{
    public partial class CartWindow : Window
    {
        public CartWindow()
        {
            InitializeComponent();
            UserNameTextBlock.Text = AppData.UserFullName;

            // Менеджер и администратор оформляют заказ на клиента, обычный пользователь — на себя
            if (AppData.IsAdmin || AppData.IsManager)
            {
                ClientComboBox.ItemsSource = AppData.Db.Users.OrderBy(u => u.LastName).ToList();
            }
            else
            {
                ClientPanel.Visibility = Visibility.Collapsed;
            }

            CartDataGrid.ItemsSource = AppData.Cart;
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            TotalTextBlock.Text = "Итого: " + AppData.Cart.Sum(i => i.Sum).ToString("N2") + " руб.";
        }

        // Список AppData.Cart не сообщает таблице об изменениях, поэтому обновляем её вручную
        private void RefreshCart()
        {
            CartDataGrid.Items.Refresh();
            UpdateTotal();
        }

        private void PlusButton_Click(object sender, RoutedEventArgs e)
        {
            // Кнопка лежит в строке таблицы, поэтому её DataContext — позиция этой строки
            OrderItem item = (OrderItem)((Button)sender).DataContext;
            if (item.Quantity + 1 > item.StockItem.Quantity)
            {
                MessageBox.Show("Больше добавить нельзя: в наличии " + item.StockItem.Quantity + " шт. этого размера.",
                                "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            item.Quantity = item.Quantity + 1;
            RefreshCart();
        }

        private void MinusButton_Click(object sender, RoutedEventArgs e)
        {
            OrderItem item = (OrderItem)((Button)sender).DataContext;
            if (item.Quantity == 1)
            {
                RemoveItem(item);
                return;
            }
            item.Quantity = item.Quantity - 1;
            RefreshCart();
        }

        private void RemoveButton_Click(object sender, RoutedEventArgs e)
        {
            OrderItem item = (OrderItem)((Button)sender).DataContext;
            RemoveItem(item);
        }

        private void RemoveItem(OrderItem item)
        {
            MessageBoxResult answer = MessageBox.Show("Удалить из заказа «" + item.PositionText + "», размер " + item.StockItem.Size.Name + "?",
                                                      "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (answer != MessageBoxResult.Yes)
            {
                return;
            }
            AppData.Cart.Remove(item);
            RefreshCart();
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            if (AppData.Cart.Count == 0)
            {
                MessageBox.Show("В заказе нет товаров. Вернитесь в каталог и добавьте хотя бы одну позицию.",
                                "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            User client = AppData.CurrentUser;
            if (ClientPanel.Visibility == Visibility.Visible)
            {
                client = ClientComboBox.SelectedItem as User;
                if (client == null)
                {
                    MessageBox.Show("Выберите клиента, на которого оформляется заказ.",
                                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            foreach (OrderItem item in AppData.Cart)
            {
                if (item.Quantity > item.StockItem.Quantity)
                {
                    MessageBox.Show("«" + item.PositionText + "», размер " + item.StockItem.Size.Name + ": в наличии только " +
                                    item.StockItem.Quantity + " шт.\nУменьшите количество.",
                                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            decimal total = AppData.Cart.Sum(i => i.Sum);
            MessageBoxResult answer = MessageBox.Show("Оформить заказ на сумму " + total.ToString("N2") + " руб.?\n" +
                                                      "После подтверждения товары будут списаны со склада.",
                                                      "Подтверждение заказа", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (answer != MessageBoxResult.Yes)
            {
                return;
            }

            Order order = new Order();
            try
            {
                order.DateOfOrder = DateTime.Today;
                order.User = client;
                foreach (OrderItem item in AppData.Cart)
                {
                    // Списываем заказанное со склада — так пересчитывается доступное количество
                    item.StockItem.Quantity = item.StockItem.Quantity - item.Quantity;
                    // В заказ кладём копию позиции: если сохранить не получится, собранный заказ останется целым
                    OrderItem newItem = new OrderItem();
                    newItem.StockItem = item.StockItem;
                    newItem.Quantity = item.Quantity;
                    newItem.PriceOfOne = item.PriceOfOne;
                    order.OrderItems.Add(newItem);
                }
                AppData.Db.Orders.Add(order);
                AppData.Db.SaveChanges();

                MessageBox.Show("Заказ № " + order.Id + " от " + order.DateOfOrder.ToString("dd.MM.yyyy") + " оформлен.\n" +
                                "Сумма: " + total.ToString("N2") + " руб.",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                AppData.Cart.Clear();
                DialogResult = true;
            }
            catch (Exception ex)
            {
                // Заказ не сохранился: возвращаем остатки, чтобы при повторе не списать товар дважды
                foreach (OrderItem item in AppData.Cart)
                {
                    item.StockItem.Quantity = item.StockItem.Quantity + item.Quantity;
                }
                AppData.Db.Orders.Remove(order);
                MessageBox.Show("Не удалось сохранить заказ.\nПроверьте подключение к базе данных и повторите попытку.\n\n" + ex.Message,
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelOrderButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult answer = MessageBox.Show("Отменить заказ? Все добавленные позиции будут удалены.",
                                                      "Отмена заказа", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (answer != MessageBoxResult.Yes)
            {
                return;
            }
            AppData.Cart.Clear();
            Close();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
