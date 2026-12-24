using System;
using System.IO;
using System.Linq;

namespace ChudoObuv
{
    public partial class Product
    {
        public int TotalQuantity
        {
            get { return StockItems.Sum(s => s.Quantity); }
        }

        public string QuantityText
        {
            get
            {
                if (TotalQuantity > 5)
                {
                    return "много";
                }
                else
                {
                    return "мало";
                }
            }
        }

        public bool IsLowStock
        {
            get { return TotalQuantity <= 3; }
        }

        // Скидка есть, если в прошлом календарном месяце не было ни одного заказа этого товара
        public bool HasDiscount
        {
            get
            {
                DateTime previousMonth = DateTime.Today.AddMonths(-1);
                foreach (StockItem stockItem in StockItems)
                {
                    foreach (OrderItem orderItem in stockItem.OrderItems)
                    {
                        DateTime orderDate = orderItem.Order.DateOfOrder;
                        if (orderDate.Year == previousMonth.Year && orderDate.Month == previousMonth.Month)
                        {
                            return false;
                        }
                    }
                }
                return true;
            }
        }

        public decimal DiscountPrice
        {
            get { return HasDiscount ? Price * 0.75m : Price; }
        }

        // Картинки лежат в папке Images рядом с .exe; если файла нет — заглушка
        public string ImagePath
        {
            get
            {
                string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                if (!string.IsNullOrEmpty(Image))
                {
                    string photoPath = Path.Combine(folder, Image);
                    if (File.Exists(photoPath))
                    {
                        return photoPath;
                    }
                }
                return Path.Combine(folder, "picture.png");
            }
        }

        // Размерный ряд: все размеры товара через запятую
        public string SizeRange
        {
            get { return string.Join(", ", StockItems.OrderBy(s => s.SizesId).Select(s => s.Size.Name)); }
        }
    }
}
