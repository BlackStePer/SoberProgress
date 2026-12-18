using DIContainer;
using Microsoft.EntityFrameworkCore;
using SoberProgress.DataAccess;
using SoberProgress.Domain;
using SoberProgress.Domain.ModelInterfaces;
using SoberProgress.Domain.Services;
using SoberProgress.ViewModel;
using System.Windows;
using WPF.Views;

namespace WPF
{
    /// <summary>
    /// View менеджер
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var container = new Danject();

            container.Bind<DbContext, AlcoDbContext>(Lifetime.Singleton);
            container.Bind<AlcoDbContext, AlcoDbContext>(Lifetime.Transient);
            container.Bind<IRepository<AlcoUser>, EntityRepository<AlcoUser>>(Lifetime.Singleton);
            container.Bind<ICRUDRepository<AlcoUser>, EntityRepository<AlcoUser>>(Lifetime.Singleton);

            container.Bind<UserManagementService, UserManagementService>(Lifetime.Transient);
            container.Bind<SobrietyTherapyService, SobrietyTherapyService>(Lifetime.Transient);
            container.Bind<SobrietyAnalyticsService, SobrietyAnalyticsService>(Lifetime.Transient);
            container.Bind<ISoberService, SoberService>(Lifetime.Singleton);

            container.Bind<MainWindow, MainWindow>(Lifetime.Transient);
            container.Bind<AddUserWindow, AddUserWindow>(Lifetime.Transient);
            container.Bind<AddUserViewModel, AddUserViewModel>(Lifetime.Transient);

            ViewModelManager vmManager = null!;
            vmManager = new ViewModelManager(
                () => new MainViewModel(container.Resolve<ISoberService>(), vmManager),
                () => container.Resolve<AddUserViewModel>());

            var viewManager = new ViewManager(
                vmManager,
                () => container.Resolve<MainWindow>(),
                () => container.Resolve<AddUserWindow>());

            viewManager.Run();
        }
    }
}