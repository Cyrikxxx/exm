using System.Windows;
using System.Windows.Markup;
using System.Windows.Threading;

namespace ChudoObuv
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            // Русский формат для всего приложения: 1 234,50 и даты 18.12.2026 (по умолчанию WPF берёт en-US)
            FrameworkElement.LanguageProperty.OverrideMetadata(typeof(FrameworkElement),
                new FrameworkPropertyMetadata(XmlLanguage.GetLanguage("ru-RU")));
            base.OnStartup(e);
        }

        // Последняя линия защиты: непойманная ошибка показывается сообщением, а программа не закрывается
        private void Application_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            MessageBox.Show("Произошла непредвиденная ошибка:\n" + e.Exception.Message +
                            "\n\nПовторите действие. Если ошибка повторится, перезапустите приложение.",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
        }
    }
}
