using DIContainer;
using PresenterSpace;
using SoberProgress.DataAccess;
using SoberProgress.Domain;
using SoberProgress.Domain.ModelInterfaces;
using SoberProgress.Domain.Services;

namespace SoberProgress.Presentation
{
    /// <summary>
    /// Основная точка входа и корень композиции зависимостей приложения.
    /// </summary>
    class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            var container = new Danject();

            container.Bind<UserManagementService, UserManagementService>(Lifetime.Transient);
            container.Bind<SobrietyTherapyService, SobrietyTherapyService>(Lifetime.Transient);
            container.Bind<SobrietyAnalyticsService, SobrietyAnalyticsService>(Lifetime.Transient);
            container.Bind<ISoberService, SoberService>(Lifetime.Transient);
            container.Bind<Presenter, Presenter>(Lifetime.Transient);

            Console.Title = "SoberProgress - Точка сборки IoC/DI";
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("==================================================");
            Console.WriteLine("    АРХИТЕКТУРНЫЙ КОРЕНЬ КОМПОЗИЦИИ (IoC)         ");
            Console.WriteLine("==================================================");
            Console.ResetColor();
            Console.WriteLine("Выберите режим отображения приложения:");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("1 [WinForms]  — Графический оконный интерфейс");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("2 [Console]   — Текстовый терминальный интерфейс");
            Console.ResetColor();
            Console.WriteLine("--------------------------------------------------");
            Console.Write("Ваш выбор (1 или 2): ");

            string choice = Console.ReadLine()?.Trim();

            if (choice == "1")
            {
                container.Bind<ICRUDRepository<AlcoUser>, EntityRepository<AlcoUser>>(Lifetime.Singleton);
                container.Bind<IView, WinFormsView.MainForm>(Lifetime.Transient);

                Console.WriteLine("\nИспользование EntityRepository...");
                Console.WriteLine("Запуск графического интерфейса WinForms...");

                var presenter = container.Resolve<Presenter>();
                presenter.Launch();
            }
            else if (choice == "2")
            {
                container.Bind<ICRUDRepository<AlcoUser>, DapperRepository<AlcoUser>>(Lifetime.Singleton);
                container.Bind<IView, ConsoleView.ConsoleView>(Lifetime.Transient);

                Console.WriteLine("\nИспользование DapperRepository...");
                Console.WriteLine("Запуск текстового интерфейса...");
                Thread.Sleep(1000);

                var presenter = container.Resolve<Presenter>();
                presenter.Launch();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nНеверный выбор. Работа программы завершена.");
                Console.ResetColor();
                Console.ReadKey();
            }
        }
    }
}