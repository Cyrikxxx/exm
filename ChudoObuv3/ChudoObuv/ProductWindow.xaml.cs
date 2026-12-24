using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ChudoObuv
{
    public partial class ProductWindow : Window
    {
        private Product product;

        public ProductWindow(Product selectedProduct)
        {
            InitializeComponent();
            product = selectedProduct;
            // Все {Binding} в окне берут значения из этого товара
            DataContext = product;
            UserNameTextBlock.Text = AppData.UserFullName;

            SizeComboBox.ItemsSource = product.StockItems
                .Where(s => s.Quantity > 0)
                .OrderBy(s => s.SizesId)
                .ToList();

            if (SizeComboBox.Items.Count == 0)
            {
                AvailableTextBlock.Text = "Нет в наличии";
                AddButton.IsEnabled = false;
            }
            else
            {
                SizeComboBox.SelectedIndex = 0;
            }
        }

        // Сколько ещё можно добавить: остаток минус то, что уже лежит в собираемом заказе
        private int GetAvailable(StockItem stockItem)
        {
            int inCart = AppData.Cart.Where(i => i.StockItem == stockItem).Sum(i => i.Quantity);
            return stockItem.Quantity - inCart;
        }

        private void SizeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            StockItem stockItem = SizeComboBox.SelectedItem as StockItem;
            if (stockItem != null)
            {
                AvailableTextBlock.Text = "можно добавить: " + GetAvailable(stockItem) + " шт.";
            }
        }

        private void QuantityTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Пропускаем в поле только цифры
            e.Handled = !e.Text.All(char.IsDigit);
        }

        private void QuantityTextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            // Пробел не приходит в PreviewTextInput, поэтому блокируем его здесь
            if (e.Key == Key.Space)
            {
                e.Handled = true;
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            StockItem stockItem = SizeComboBox.SelectedItem as StockItem;
            if (stockItem == null)
            {
                MessageBox.Show("Выберите размер в списке «Размер».",
                                "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int quantity;
            if (!int.TryParse(QuantityTextBox.Text, out quantity) || quantity <= 0)
            {
                MessageBox.Show("Количество должно быть целым числом больше нуля.\nВведите, например, 1.",
                                "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                QuantityTextBox.Focus();
                return;
            }

            int available = GetAvailable(stockItem);
            if (quantity > available)
            {
                MessageBox.Show("Размера " + stockItem.Size.Name + " можно добавить не больше " + available + " шт. " +
                                "(с учётом того, что уже есть в заказе).\nУменьшите количество.",
                                "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                QuantityTextBox.Focus();
                return;
            }

            // Если этот размер уже в заказе — увеличиваем количество, иначе добавляем новую позицию
            OrderItem cartItem = AppData.Cart.FirstOrDefault(i => i.StockItem == stockItem);
            if (cartItem == null)
            {
                cartItem = new OrderItem();
                cartItem.StockItem = stockItem;
                cartItem.Quantity = quantity;
                // Цена фиксируется в момент заказа, со скидкой
                cartItem.PriceOfOne = product.DiscountPrice;
                AppData.Cart.Add(cartItem);
            }
            else
            {
                cartItem.Quantity = cartItem.Quantity + quantity;
            }

            MessageBox.Show("«" + product.Name + "», размер " + stockItem.Size.Name + ", " + quantity + " шт. — добавлено в заказ.\n" +
                            "Чтобы завершить, перейдите к оформлению заказа.",
                            "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
