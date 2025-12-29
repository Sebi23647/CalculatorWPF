









using System.Windows;
using System.Windows.Controls;
using CalculatorWPF.Views;
using CalculatorWPF.Services;
using CalculatorWPF.Models;

namespace CalculatorWPF
{
    public partial class MainWindow : Window
    {
        private ContextMenu modeContextMenu;

        public MainWindow()
        {
            InitializeComponent();
            LoadUserPreferences();
            InitializeContextMenu();
        }


        private void OrderOfOperationsMenuItem_Checked(object sender, RoutedEventArgs e)
        {
            if (CalculatorContent.Content is StandardCalculator standardCalculator)
            {
                standardCalculator.SetRespectOrderOfOperations(true);
            }
        }

        private void OrderOfOperationsMenuItem_Unchecked(object sender, RoutedEventArgs e)
        {
            if (CalculatorContent.Content is StandardCalculator standardCalculator)
            {
                standardCalculator.SetRespectOrderOfOperations(false);
            }
        }




        public string GetDisplayText()
        {
            if (CalculatorContent.Content is StandardCalculator standardCalculator)
            {
                return standardCalculator.GetDisplayText();
            }
            return "0";
        }

        public void UpdateMemoryButtons()
        {
            if (CalculatorContent.Content is StandardCalculator standardCalculator)
            {
                standardCalculator.UpdateMemoryButtons();
            }
        }

        private void InitializeContextMenu()
        {
            modeContextMenu = new ContextMenu();
            MenuItem standardModeMenuItem = new MenuItem { Header = "Standard" };
            standardModeMenuItem.Click += StandardMode_Click;
            MenuItem programmerModeMenuItem = new MenuItem { Header = "Programmer" };
            programmerModeMenuItem.Click += ProgrammerMode_Click;

            modeContextMenu.Items.Add(standardModeMenuItem);
            modeContextMenu.Items.Add(programmerModeMenuItem);
        }

        private void LoadUserPreferences()
        {
            SettingsModel settings = PersistenceService.LoadSettings();
            DigitGroupingMenuItem.IsChecked = settings.IsDigitGroupingEnabled;
            string programmerBase = settings.ProgrammerBase;
            if (settings.CalculatorMode == "Programmer")
            {
                LoadProgrammerCalculator(programmerBase);
            }
            else
            {
                LoadStandardCalculator();
            }
        }

        private void LoadStandardCalculator()
        {
            CalculatorContent.Content = new StandardCalculator();
        }

        private void LoadProgrammerCalculator(string programmerBase)
        {
            var programmerCalculator = new ProgrammerCalculator();
            programmerCalculator.SetBase(programmerBase); 
            CalculatorContent.Content = programmerCalculator;
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            var helpWindow = new HelpWindow();
            helpWindow.ShowDialog();
        }

        private void DigitGroupingMenuItem_Checked(object sender, RoutedEventArgs e)
        {
            UpdateDigitGroupingSetting(true);
        }

        private void DigitGroupingMenuItem_Unchecked(object sender, RoutedEventArgs e)
        {
            UpdateDigitGroupingSetting(false);
        }

        private void UpdateDigitGroupingSetting(bool isEnabled)
        {
            SettingsModel settings = PersistenceService.LoadSettings();
            settings.IsDigitGroupingEnabled = isEnabled;
            PersistenceService.SaveSettings(settings);
        }

        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {
            modeContextMenu.PlacementTarget = sender as MenuItem;
            modeContextMenu.Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom;
            modeContextMenu.IsOpen = true;
        }

        private void StandardMode_Click(object sender, RoutedEventArgs e)
        {
            UpdateCalculatorMode("Standard");
            LoadStandardCalculator();
        }

        private void ProgrammerMode_Click(object sender, RoutedEventArgs e)
        {
            SettingsModel settings = PersistenceService.LoadSettings();
            string programmerBase = settings.ProgrammerBase;
            UpdateCalculatorMode("Programmer");
            LoadProgrammerCalculator(programmerBase);
        }

        private void UpdateCalculatorMode(string mode)
        {
            SettingsModel settings = PersistenceService.LoadSettings();
            settings.CalculatorMode = mode;
            PersistenceService.SaveSettings(settings);
        }

        private void Cut_Click(object sender, RoutedEventArgs e)
        {
            if (CalculatorContent.Content is StandardCalculator standardCalculator)
            {
                standardCalculator.Cut_Click(sender, e);
            }
            else if (CalculatorContent.Content is ProgrammerCalculator programmerCalculator)
            {
                programmerCalculator.Cut_Click(sender, e);
            }
        }

        private void Copy_Click(object sender, RoutedEventArgs e)
        {
            if (CalculatorContent.Content is StandardCalculator standardCalculator)
            {
                standardCalculator.Copy_Click(sender, e);
            }
            else if (CalculatorContent.Content is ProgrammerCalculator programmerCalculator)
            {
                programmerCalculator.Copy_Click(sender, e);
            }
        }

        private void Paste_Click(object sender, RoutedEventArgs e)
        {
            if (CalculatorContent.Content is StandardCalculator standardCalculator)
            {
                standardCalculator.Paste_Click(sender, e);
            }
            else if (CalculatorContent.Content is ProgrammerCalculator programmerCalculator)
            {
                programmerCalculator.Paste_Click(sender, e);
            }
        }
    }
}






