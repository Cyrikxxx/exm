namespace ChudoObuv
{
    public partial class OrderItem
    {
        // «Производство | Наименование» — так позиция показывается в заказе
        public string PositionText
        {
            get { return StockItem.Product.Manufacturer.Name + " | " + StockItem.Product.Name; }
        }

        public decimal Sum
        {
            get { return Quantity * PriceOfOne; }
        }
    }
}
