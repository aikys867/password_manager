using System.Windows;
using password_manager.Views;

namespace password_manager
{
    public partial class App : Application
    {
        // При запуске приложения показываем окно входа
        protected override void OnStartup(StartupEventArgs e)
        {
            new LoginWindow().Show();
            base.OnStartup(e);
        }
    }
}