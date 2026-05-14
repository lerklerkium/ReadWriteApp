using System.Configuration;
using System.Data;
using System.Windows;
using ReadWriteApp.Helpers;

namespace ReadWriteApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            AppLogger.LogInfo("Приложение запущено");

            // глобальный обработчик необработанных исключений
            this.DispatcherUnhandledException += App_DispatcherUnhandledException;

            // обработчик исключений для других потоков
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        }

        private void App_DispatcherUnhandledException(object sender,
            System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            string errorMessage = $"Произошла непредвиденная ошибка:\n\n{e.Exception.Message}";

            if (e.Exception.InnerException != null)
            {
                errorMessage += $"\n\nВнутреннее исключение:\n{e.Exception.InnerException.Message}";
            }

            errorMessage += $"\n\nStack Trace:\n{e.Exception.StackTrace}";

            AppLogger.LogError("Необработанное исключение в UI потоке", e.Exception);

            MessageBox.Show(errorMessage,
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

            e.Handled = true;
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                AppLogger.LogError("Необработанное исключение в домене приложения", ex);

                MessageBox.Show($"Критическая ошибка:\n{ex.Message}",
                    "Критическая ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            AppLogger.LogInfo("Приложение завершено");
            base.OnExit(e);
        }
    }

}
