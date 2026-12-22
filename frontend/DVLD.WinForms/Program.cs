using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Features.Auth;
using DVLD.WinForms.Features.Dashboard;
using DVLD.WinForms.Properties;
using Microsoft.Extensions.DependencyInjection;

namespace DVLD.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                if (Settings.Default.UpgradeRequired)
                {
                    Settings.Default.Upgrade();
                    Settings.Default.UpgradeRequired = false;
                    Settings.Default.Save();
                }
            }
            catch
            {
            }

            var serviceProvider = DependencyContainer.ConfigureServices();
            using var startupScope = serviceProvider.CreateScope();
            using var loginPresenter = startupScope.ServiceProvider.GetRequiredService<LoginPresenter>();
            Application.Run((Form)loginPresenter.ViewInstance);
        }
    }
}
