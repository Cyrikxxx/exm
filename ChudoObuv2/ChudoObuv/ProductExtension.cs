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
            get { return TotalQuantity > 5 ? "много" : "мало"; }
        }
        public bool IsLowStock
        {
            get { return TotalQuantity <= 3; }
        }

        public bool HasDiscount
        {
            get
            {
                DateTime previousMonth = DateTime.Today.AddMonths(-1);
                foreach (StockItem size in StockItems)
                {
                    foreach (OrderItem purchase in size.OrderItems)
                    {
                        DateTime orderDate = purchase.Order.DateOfOrder;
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

        public string ImagePath
        {
            get
            {
                string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");

                if (Image != null && Image != "")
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
    }
}
