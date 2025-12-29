



using System.Windows;
using CalculatorWPF.Services;
using CalculatorWPF.Models;
using CalculatorWPF.Views;

namespace CalculatorWPF
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            SettingsModel settings = PersistenceService.LoadSettings();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            base.OnExit(e);

            SettingsModel settings = PersistenceService.LoadSettings();

            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                if (mainWindow.CalculatorContent.Content is ProgrammerCalculator programmerCalculator)
                {
                    settings.ProgrammerBase = programmerCalculator.GetCurrentBase();
                }

                settings.IsDigitGroupingEnabled = mainWindow.DigitGroupingMenuItem.IsChecked;
                settings.CalculatorMode = mainWindow.CalculatorContent.Content is ProgrammerCalculator ? "Programmer" : "Standard";
            }

            PersistenceService.SaveSettings(settings);
        }
    }
}

