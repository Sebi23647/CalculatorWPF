using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using CalculatorWPF.Helpers;
using CalculatorWPF.Models;
using CalculatorWPF.Services;

namespace CalculatorWPF.Views
{
    public partial class ProgrammerCalculator : UserControl
    {
        private CalculatorModel calculatorModel;
        private string currentMode;
        private double currentValue;
        private string currentOperator;
        private bool isNewEntry;

        public ProgrammerCalculator()
        {
            InitializeComponent();
            calculatorModel = new CalculatorModel();
            currentValue = 0;
            currentOperator = string.Empty;
            isNewEntry = true;
            Display.Text = "0";
            UpdateModeButtons();
            UpdateNumberButtons();

            this.Loaded += ProgrammerCalculator_Loaded;
        }

        public void SetBase(string baseValue)
        {
            currentMode = baseValue;
            UpdateModeButtons();
            UpdateNumberButtons();
        }

        public string GetCurrentBase()
        {
            return currentMode;
        }

        private void ProgrammerCalculator_Loaded(object sender, RoutedEventArgs e)
        {
            this.Focusable = true;
            this.Focus();
            Keyboard.Focus(this);
            UpdateNumberButtons();
        }

        //protected override void OnKeyDown(KeyEventArgs e)
        //{
        //    base.OnKeyDown(e);

        //    if (e.Key >= Key.D0 && e.Key <= Key.D9 && Keyboard.Modifiers == ModifierKeys.None)
        //    {
        //        Number_Click(new Button { Content = (e.Key - Key.D0).ToString() }, null);
        //    }
        //    else if (e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9)
        //    {
        //        Number_Click(new Button { Content = (e.Key - Key.NumPad0).ToString() }, null);
        //    }
        //    else if ((e.Key == Key.OemPlus && Keyboard.Modifiers == ModifierKeys.Shift) || e.Key == Key.Add)
        //    {
        //        Operator_Click(new Button { Content = "+" }, null);
        //    }
        //    else if (e.Key == Key.Subtract || e.Key == Key.OemMinus)
        //    {
        //        Operator_Click(new Button { Content = "-" }, null);
        //    }
        //    else if (e.Key == Key.Multiply || (e.Key == Key.D8 && Keyboard.Modifiers == ModifierKeys.Shift))
        //    {
        //        Operator_Click(new Button { Content = "*" }, null);
        //    }
        //    else if (e.Key == Key.Divide || e.Key == Key.OemQuestion)
        //    {
        //        Operator_Click(new Button { Content = "/" }, null);
        //    }
        //    else if (e.Key == Key.Enter || (e.Key == Key.OemPlus && Keyboard.Modifiers == ModifierKeys.None))
        //    {
        //        Equals_Click(new Button { Content = "=" }, null);
        //    }
        //    else if (e.Key == Key.X && Keyboard.Modifiers == ModifierKeys.Control)
        //    {
        //        Cut_Click(null, null);
        //    }
        //    else if (e.Key == Key.C && Keyboard.Modifiers == ModifierKeys.Control)
        //    {
        //        Copy_Click(null, null);
        //    }
        //    else if (e.Key == Key.V && Keyboard.Modifiers == ModifierKeys.Control)
        //    {
        //        Paste_Click(null, null);
        //    }
        //    else if (e.Key == Key.Back)
        //    {
        //        Clear_Click(null, null);
        //    }
        //}

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (HandleClipboardCommands(e) || HandleClearCommands(e))
                return;

            if (HandleOperatorKeys(e))
                return;

            switch (currentMode)
            {
                case "BIN":
                    HandleNumberKeys(e, "01");
                    break;
                case "OCT":
                    HandleNumberKeys(e, "01234567");
                    break;
                case "DEC":
                    HandleNumberKeys(e, "0123456789");
                    break;
                case "HEX":
                    HandleNumberKeys(e, "0123456789ABCDEF");
                    break;
            }
        }

        private bool HandleClipboardCommands(KeyEventArgs e)
        {
            if (Keyboard.Modifiers == ModifierKeys.Control)
            {
                switch (e.Key)
                {
                    case Key.X:
                        Cut_Click(null, null);
                        return true;
                    case Key.C:
                        Copy_Click(null, null);
                        return true;
                    case Key.V:
                        Paste_Click(null, null);
                        return true;
                }
            }
            return false;
        }

        private bool HandleClearCommands(KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                Clear_Click(null, null);
                return true;
            }
            if (e.Key == Key.Back)
            {
                ClearEntry_Click(null, null);
                return true;
            }
            return false;
        }

        private bool HandleOperatorKeys(KeyEventArgs e)
        {
            string op = null;

            if (e.Key == Key.Add || (e.Key == Key.OemPlus && Keyboard.Modifiers != ModifierKeys.Shift))
                op = "+";
            else if (e.Key == Key.Subtract || e.Key == Key.OemMinus)
                op = "-";
            else if (e.Key == Key.Multiply || (e.Key == Key.D8 && Keyboard.Modifiers == ModifierKeys.Shift))
                op = "*";
            else if (e.Key == Key.Divide || e.Key == Key.Oem2) 
                op = "/";
            else if (e.Key == Key.Enter || (e.Key == Key.OemPlus && Keyboard.Modifiers == ModifierKeys.Shift))
                op = "=";
            else if (e.Key == Key.Oem5 || (e.Key == Key.D5 && Keyboard.Modifiers == ModifierKeys.Shift))
                op = "%";

            if (op != null)
            {
                if (op == "=")
                    Equals_Click(new Button { Content = op }, null);
                else if (op == "%")
                    Percent_Click(new Button { Content = op }, null);
                else
                    Operator_Click(new Button { Content = op }, null);
                return true;
            }
            return false;
        }

        private void HandleNumberKeys(KeyEventArgs e, string validChars)
        {
            char keyChar = '\0';

            if (e.Key >= Key.D0 && e.Key <= Key.D9)
                keyChar = (char)('0' + (e.Key - Key.D0));
            else if (e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9)
                keyChar = (char)('0' + (e.Key - Key.NumPad0));
            else if (e.Key >= Key.A && e.Key <= Key.F)
                keyChar = (char)('A' + (e.Key - Key.A));

            if (keyChar != '\0' && validChars.Contains(keyChar))
            {
                Number_Click(new Button { Content = keyChar.ToString() }, null);
            }
        }
        public void Cut_Click(object sender, RoutedEventArgs e)
        {
            ClipboardService.CopyToClipboard(Display.Text);
            Display.Text = "0";
            isNewEntry = true;
        }

        public void Copy_Click(object sender, RoutedEventArgs e)
        {
            ClipboardService.CopyToClipboard(Display.Text);
        }

        public void Paste_Click(object sender, RoutedEventArgs e)
        {
            string clipboardText = ClipboardService.PasteFromClipboard();
            if (isNewEntry || Display.Text == "0")
            {
                Display.Text = clipboardText;
                isNewEntry = false;
            }
            else
            {
                Display.Text += clipboardText;
            }
            UpdateDisplay();
        }

        private void ModeButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null)
            {
                ConvertDisplayValueToNewMode(button.Content.ToString());
                currentMode = button.Content.ToString();
                UpdateModeButtons();
                UpdateNumberButtons();

                SettingsModel settings = PersistenceService.LoadSettings();
                settings.ProgrammerBase = currentMode;
                PersistenceService.SaveSettings(settings);
            }
        }

        private void ConvertDisplayValueToNewMode(string newMode)
        {
            try
            {
                double currentValueInDecimal = ConvertToDecimal(NumberFormatter.RemoveSeparators(Display.Text), currentMode);

                string newValue;
                switch (newMode)
                {
                    case "HEX":
                        newValue = NumberFormatter.FormatProgrammerNumber(Convert.ToString((int)currentValueInDecimal, 16).ToUpper(), "HEX", true);
                        break;
                    case "DEC":
                        newValue = NumberFormatter.FormatProgrammerNumber(currentValueInDecimal.ToString(), "DEC", true);
                        break;
                    case "OCT":
                        newValue = NumberFormatter.FormatProgrammerNumber(Convert.ToString((int)currentValueInDecimal, 8), "OCT", true);
                        break;
                    case "BIN":
                        newValue = NumberFormatter.FormatProgrammerNumber(Convert.ToString((int)currentValueInDecimal, 2), "BIN", true);
                        break;
                    default:
                        newValue = Display.Text;
                        break;
                }

                Display.Text = newValue;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error converting value: {ex.Message}");
            }
        }

        private int GetBaseFromMode(string mode)
        {
            return mode switch
            {
                "HEX" => 16,
                "DEC" => 10,
                "OCT" => 8,
                "BIN" => 2,
                _ => 10,
            };
        }

        private void UpdateModeButtons()
        {
            try
            {
                double value = ConvertToDecimal(NumberFormatter.RemoveSeparators(Display.Text), currentMode);
                int intValue = (int)value;
                SettingsModel settings = PersistenceService.LoadSettings();
                bool isDigitGroupingEnabled = settings.IsDigitGroupingEnabled;
                if (isDigitGroupingEnabled)
                {
                    HexLabel.Text = NumberFormatter.FormatProgrammerNumber(Convert.ToString(intValue, 16).ToUpper(), "HEX", true);
                    DecLabel.Text = NumberFormatter.FormatProgrammerNumber(intValue.ToString(), "DEC", true);
                    OctLabel.Text = NumberFormatter.FormatProgrammerNumber(Convert.ToString(intValue, 8), "OCT", true);
                    BinLabel.Text = NumberFormatter.FormatProgrammerNumber(Convert.ToString(intValue, 2), "BIN", true);

                }
                else
                {
                    HexLabel.Text = Convert.ToString(intValue, 16).ToUpper();
                    DecLabel.Text = intValue.ToString();
                    OctLabel.Text = Convert.ToString(intValue, 8);
                    BinLabel.Text = Convert.ToString(intValue, 2);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating mode buttons: {ex.Message}");
            }
        }

        private void UpdateNumberButtons()
        {
            bool isHex = currentMode == "HEX";
            bool isDec = currentMode == "DEC";
            bool isOct = currentMode == "OCT";
            bool isBin = currentMode == "BIN";

            UpdateButtonState("A", isHex);
            UpdateButtonState("B", isHex);
            UpdateButtonState("C", isHex);
            UpdateButtonState("D", isHex);
            UpdateButtonState("E", isHex);
            UpdateButtonState("F", isHex);

            UpdateButtonState("0", true);
            UpdateButtonState("1", true);
            UpdateButtonState("2", isHex || isDec || isOct);
            UpdateButtonState("3", isHex || isDec || isOct);
            UpdateButtonState("4", isHex || isDec || isOct);
            UpdateButtonState("5", isHex || isDec || isOct);
            UpdateButtonState("6", isHex || isDec || isOct);
            UpdateButtonState("7", isHex || isDec || isOct);
            UpdateButtonState("8", isHex || isDec);
            UpdateButtonState("9", isHex || isDec);
        }

        private void UpdateButtonState(string content, bool isEnabled)
        {
            var buttons = FindVisualChildren<Button>(this);
            foreach (var button in buttons)
            {
                if (button.Content.ToString() == content)
                {
                    button.IsEnabled = isEnabled;
                    button.Foreground = isEnabled ? Brushes.Black : Brushes.Gray;
                }
            }
        }

        private static IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj != null)
            {
                for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
                {
                    DependencyObject child = VisualTreeHelper.GetChild(depObj, i);
                    if (child != null && child is T)
                    {
                        yield return (T)child;
                    }

                    foreach (T childOfChild in FindVisualChildren<T>(child))
                    {
                        yield return childOfChild;
                    }
                }
            }
        }

        private void Number_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null && button.IsEnabled)
            {
                if (isNewEntry)
                {
                    Display.Text = button.Content.ToString();
                    isNewEntry = false;
                }
                else
                {
                    Display.Text += button.Content.ToString();
                }
                UpdateDisplay();
            }
        }

        private void Operator_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null)
            {
                if (!isNewEntry)
                {
                    Calculate();
                }
                // Convertim valoarea curenta in baza 10
                currentValue = ConvertToDecimal(NumberFormatter.RemoveSeparators(Display.Text), currentMode); 
                currentOperator = button.Content.ToString();
                isNewEntry = true;
            }
        }

        private void Equals_Click(object sender, RoutedEventArgs e)
        {
            Calculate();
            currentOperator = string.Empty;
            UpdateDisplay();
        }

        private void Calculate()
        {
            if (!string.IsNullOrEmpty(currentOperator))
            {
                // Convertim noua valoare in baza 10
                double newValue = ConvertToDecimal(NumberFormatter.RemoveSeparators(Display.Text), currentMode); 
                double result = currentValue;

                switch (currentOperator)
                {
                    case "+":
                        result = calculatorModel.Add(currentValue, newValue);
                        break;
                    case "-":
                        result = calculatorModel.Subtract(currentValue, newValue);
                        break;
                    case "*":
                        result = calculatorModel.Multiply(currentValue, newValue);
                        break;
                    case "/":
                        result = calculatorModel.Divide(currentValue, newValue);
                        break;
                }
                // Convertim rezultatul in baza curenta
                Display.Text = NumberFormatter.FormatProgrammerNumber(ConvertResultToCurrentMode(result), currentMode, true); 
                currentValue = result;
                isNewEntry = true;
                UpdateModeButtonsFromDecimal(result);
            }
        }

        private string ConvertResultToCurrentMode(double result)
        {
            string newValue;
            int intResult = (int)result;
            switch (currentMode)
            {
                case "HEX":
                    newValue = Convert.ToString(intResult, 16).ToUpper();
                    break;
                case "DEC":
                    newValue = intResult.ToString();
                    break;
                case "OCT":
                    newValue = Convert.ToString(intResult, 8);
                    break;
                case "BIN":
                    newValue = Convert.ToString(intResult, 2);
                    break;
                default:
                    newValue = intResult.ToString();
                    break;
            }
            return newValue;
        }

        private double ConvertToDecimal(string value, string mode)
        {
            int baseValue = GetBaseFromMode(mode);
            return Convert.ToInt32(value, baseValue);
        }

        private void UpdateModeButtonsFromDecimal(double value)
        {
            try
            {
                int intValue = (int)value;
                HexLabel.Text = NumberFormatter.FormatProgrammerNumber(Convert.ToString(intValue, 16).ToUpper(), "HEX", true);
                DecLabel.Text = NumberFormatter.FormatProgrammerNumber(intValue.ToString(), "DEC", true);
                OctLabel.Text = NumberFormatter.FormatProgrammerNumber(Convert.ToString(intValue, 8), "OCT", true);
                BinLabel.Text = NumberFormatter.FormatProgrammerNumber(Convert.ToString(intValue, 2), "BIN", true);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating mode buttons: {ex.Message}");
            }
        }

        private void ClearEntry_Click(object sender, RoutedEventArgs e)
        {
            if (Display.Text.Length > 1)
            {
                //Display.Text = Display.Text.Substring(0, Display.Text.Length - 1);
                Display.Text = Display.Text.Substring(0, Display.Text.Length - 1);
                string text = Display.Text.Substring(0, Display.Text.Length - 1);
                double.TryParse(text, out double currentValue);
            }
            else
            {
                Display.Text = "0";
                isNewEntry = true;
            }
            UpdateDisplay();
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            Display.Text = "0";
            currentValue = 0;
            currentOperator = string.Empty;
            isNewEntry = true;
            UpdateDisplay();
        }

        private void ShiftLeft_Click(object sender, RoutedEventArgs e)
        {
            int value = (int)ConvertToDecimal(NumberFormatter.RemoveSeparators(Display.Text), currentMode);
            value <<= 1;
            Display.Text = ConvertResultToCurrentMode(value);
            UpdateModeButtonsFromDecimal(value);
        }

        private void ShiftRight_Click(object sender, RoutedEventArgs e)
        {
            int value = (int)ConvertToDecimal(NumberFormatter.RemoveSeparators(Display.Text), currentMode);
            value >>= 1;
            Display.Text = ConvertResultToCurrentMode(value);
            UpdateModeButtonsFromDecimal(value);
        }

        private void Parenthesis_Click(object sender, RoutedEventArgs e)
        {
        }

        private void Percent_Click(object sender, RoutedEventArgs e)
        {
            double value = ConvertToDecimal(NumberFormatter.RemoveSeparators(Display.Text), currentMode);
            value /=100;
            Display.Text = ConvertResultToCurrentMode(value);
            UpdateModeButtonsFromDecimal(value);
        }

        private void PlusMinus_Click(object sender, RoutedEventArgs e)
        {
            double value = ConvertToDecimal(NumberFormatter.RemoveSeparators(Display.Text), currentMode);
            value = -value;
            Display.Text = ConvertResultToCurrentMode(value);
            UpdateModeButtonsFromDecimal(value);
        }

        private void Decimal_Click(object sender, RoutedEventArgs e)
        {
            if (!Display.Text.Contains("."))
            {
                Display.Text += ".";
            }
        }

        private void MemoryStore_Click(object sender, RoutedEventArgs e)
        {
            double value = ConvertToDecimal(NumberFormatter.RemoveSeparators(Display.Text), currentMode);
        }

        private void MemoryView_Click(object sender, RoutedEventArgs e)
        {
        }

        private void UpdateDisplay()
        {
            SettingsModel settings = PersistenceService.LoadSettings();
            bool isDigitGroupingEnabled = settings.IsDigitGroupingEnabled;
            if (isDigitGroupingEnabled)
            {
                Display.Text = NumberFormatter.FormatProgrammerNumber(Display.Text, currentMode, isDigitGroupingEnabled);
                UpdateModeButtons();
            }
            else
            {
                Display.Text= NumberFormatter.RemoveSeparators(Display.Text); UpdateModeButtons();
            }
        }
    }
}

