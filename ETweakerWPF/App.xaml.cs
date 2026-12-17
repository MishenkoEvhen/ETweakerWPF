using System.Windows;

namespace ETweakerWPF;

public partial class App : Application
{
    public App()
    {
        DispatcherUnhandledException += (s, e) =>
        {
            MessageBox.Show(e.Exception.ToString(), "Ошибка запуска", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
            Shutdown();
        };

        AppDomain.CurrentDomain.UnhandledException += (s, e) =>
        {
            MessageBox.Show(e.ExceptionObject.ToString(), "Критическая ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        };
    }
}