using System;
using System.Linq;
using System.Windows;

namespace ChudoObuv
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ChudoObuvEntities db = new ChudoObuvEntities();

        public MainWindow()
        {
            InitializeComponent();
            try
            {
                // Загружаем все товары из базы и показываем их в списке
                ProductsListBox.ItemsSource = db.Products.ToList();
            }
            catch (Exception ex)
            {
                // Если база недоступна, показываем сообщение, а программа не закрывается
                MessageBox.Show("Не удалось загрузить товары. Проверьте, что SQL Server запущен и база ChudoObuv создана.\n\n" + ex.Message,
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
