using System.Windows;

namespace BuildMart
{
    /// <summary>
    /// Точка входа приложения. Разбирает аргументы командной строки
    /// для демонстрационного режима (автоматический вход под ролью).
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Демонстрационный режим: demo <сценарий> — используется
            // для автоматического снятия скриншотов и отладки
            if (e.Args.Length >= 2 && e.Args[0] == "demo")
            {
                DemoRunner.Run(e.Args[1]);
                return;
            }

            new LoginWindow().Show();
        }
    }
}
