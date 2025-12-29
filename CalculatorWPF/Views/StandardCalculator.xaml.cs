//............
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using CalculatorWPF.Helpers;
using CalculatorWPF.Models;
using CalculatorWPF.Services;

namespace CalculatorWPF.Views
{
    public partial class StandardCalculator : UserControl
    {
        private CalculatorModel calculatorModel;
        private MemoryModel memoryModel;
        private double currentValue;
        private string currentOperator;
        private bool isNewEntry;

        private bool respectOrderOfOperations = false;

        public void SetRespectOrderOfOperations(bool newValue)
        {
            respectOrderOfOperations=newValue;
        }
        public StandardCalculator()
        {
            InitializeComponent();
            calculatorModel = new CalculatorModel();
            memoryModel = new MemoryModel();
            currentValue = 0;
            currentOperator = string.Empty;
            isNewEntry = true;
            Display.Text = "0";
            UpdateMemoryButtons();


            this.Loaded += StandardCalculator_Loaded;
        }

        private void StandardCalculator_Loaded(object sender, RoutedEventArgs e)
        {
            this.Focusable = true;
            this.Focus();
            Keyboard.Focus(this);
        }


        

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (HandleClipboardCommands(e) || HandleClearCommands(e))
                return;

            if (HandleOperatorKeys(e))
                return;

            HandleNumberKeys(e);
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
                Backspace_Click(null, null);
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
            else if (e.Key == Key.Divide || e.Key == Key.OemQuestion)
                op = "/";
            else if (e.Key == Key.Oem5 || (e.Key == Key.D5 && Keyboard.Modifiers == ModifierKeys.Shift))
                op = "%";
            else if (e.Key == Key.Enter || (e.Key == Key.OemPlus && Keyboard.Modifiers == ModifierKeys.None))
                op = "=";
            else if (e.Key == Key.OemPeriod && Keyboard.Modifiers == ModifierKeys.Shift)
                op = ".";



            if (op != null)
            {
                if (op == "=")
                    Equals_Click(new Button { Content = op }, null);
                else if (op == "%")
                {
                    Percent_Click(new Button { Content = op }, null);
                }
                else if (op == ".")
                {
                    Decimal_Click(new Button { Content = op }, null);
                }
                else {
                    Operator_Click(new Button { Content = op }, null);
                }
                    
                return true;
            }
            return false;
        }

        private void HandleNumberKeys(KeyEventArgs e)
        {
            if (Keyboard.Modifiers == ModifierKeys.None)
            {
                if (e.Key >= Key.D0 && e.Key <= Key.D9)
                {
                    Number_Click(new Button { Content = (e.Key - Key.D0).ToString() }, null);
                }
                else if (e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9)
                {
                    Number_Click(new Button { Content = (e.Key - Key.NumPad0).ToString() }, null);
                }
            }
        }
        // Add Cut, Copy, Paste functionality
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
                //Display.Text += clipboardText;
                Display.Text = clipboardText;
            }
            UpdateDisplay();
        }


        public string GetDisplayText()
        {
            return Display.Text;
        }

        private void Number_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null)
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

        //private void Operator_Click(object sender, RoutedEventArgs e)
        //{
        //    Button button = sender as Button;
        //    if (button != null)
        //    {
        //        if (!isNewEntry)
        //        {
        //            currentValue = double.Parse(Display.Text);
        //            isNewEntry = true; 
        //        }
        //        currentOperator = button.Content.ToString();
        //    }
        //}

        private void Operator_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null)
            {
                if (!isNewEntry)
                {
                    Calculate();
                }
                currentValue = double.Parse(Display.Text);
                currentOperator = button.Content.ToString();
                isNewEntry = true;
            }
        }

        //private void Equals_Click(object sender, RoutedEventArgs e)
        //{
        //    if (!isNewEntry)
        //    {
        //        Calculate();
        //    }
        //    currentOperator = string.Empty;
        //}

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
                double newValue = double.Parse(Display.Text);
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

                Display.Text = result.ToString();
                currentValue = result;
                isNewEntry = true;
                //currentOperator = string.Empty; 
            }
        }

        

        private void ClearEntry_Click(object sender, RoutedEventArgs e)
        {
            Display.Text = "0";
            isNewEntry = true;
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            Display.Text = "0";
            currentValue = 0;
            currentOperator = string.Empty;
            isNewEntry = true;
            UpdateDisplay();
        }

        private void Backspace_Click(object sender, RoutedEventArgs e)
        {
            if (Display.Text.Length > 1)
            {
                Display.Text = Display.Text.Substring(0, Display.Text.Length - 1);
                string text = Display.Text.Substring(0, Display.Text.Length - 1);
                double.TryParse(text, out double currentValue);

            }
            else
            {
                Display.Text = "0";
                //currentValue = 0;
                //currentOperator = string.Empty;
                isNewEntry = true;
            }
            UpdateDisplay();
        }

        private void PlusMinus_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(Display.Text, out double value))
            {
                Display.Text = (-value).ToString();
            }
        }

        private void Decimal_Click(object sender, RoutedEventArgs e)
        {
            if (!Display.Text.Contains("."))
            {
                Display.Text += ".";
            }
            UpdateDisplay();
        }

        private void MemoryClear_Click(object sender, RoutedEventArgs e)
        {
            double value = double.Parse(Display.Text);
            memoryModel.ClearMemory(value);
            UpdateMemoryButtons();
        }

        private void MemoryRecall_Click(object sender, RoutedEventArgs e)
        {
            double? memoryValue = memoryModel.RecallMemory();
            if (memoryValue.HasValue)
            {
                currentValue = memoryValue.Value;
                Display.Text = memoryValue.Value.ToString();
            }
        }

        //private void MemoryAdd_Click(object sender, RoutedEventArgs e)
        //{
        //    double value = double.Parse(Display.Text);
        //    memoryModel.AddToMemory(value, value);
        //    UpdateMemoryButtons();
        //}

        //private void MemorySubtract_Click(object sender, RoutedEventArgs e)
        //{
        //    double value = double.Parse(Display.Text);
        //    memoryModel.SubtractFromMemory(value, value);
        //    UpdateMemoryButtons();
        //}

        private void MemoryAdd_Click(object sender, RoutedEventArgs e)
        {
            double value = double.Parse(Display.Text);
            double? memoryValue = memoryModel.RecallMemory();
            if (memoryValue.HasValue)
            {
                value += memoryValue.Value;
                Display.Text = value.ToString();
            }
            UpdateMemoryButtons();
        }

        private void MemorySubtract_Click(object sender, RoutedEventArgs e)
        {
            double value = double.Parse(Display.Text);
            double? memoryValue = memoryModel.RecallMemory();
            if (memoryValue.HasValue)
            {
                value -= memoryValue.Value;
                Display.Text = value.ToString();
            }
            UpdateMemoryButtons();
        }

        //private void MemoryStore_Click(object sender, RoutedEventArgs e)
        //{
        //    double value = double.Parse(Display.Text);
        //    memoryModel.StoreInMemory(value);
        //    UpdateMemoryButtons();
        //}

        private void MemoryStore_Click(object sender, RoutedEventArgs e)
        {
            double value = double.Parse(Display.Text);
            memoryModel.StoreInMemory(value);
            UpdateMemoryButtons();
        }

        private void MemoryView_Click(object sender, RoutedEventArgs e)
        {
            var memoryViewWindow = new MemoryViewWindow(memoryModel);
            memoryViewWindow.Show();
        }

        public void UpdateMemoryButtons()
        {
            bool hasMemory = memoryModel.HasMemory();
            MCButton.IsEnabled = hasMemory;
            MRButton.IsEnabled = hasMemory;
            MVButton.IsEnabled = hasMemory;

            MCButton.Foreground = hasMemory ? Brushes.Black : Brushes.Gray;
            MRButton.Foreground = hasMemory ? Brushes.Black : Brushes.Gray;
            MVButton.Foreground = hasMemory ? Brushes.Black : Brushes.Gray;
        }

        private void Percent_Click(object sender, RoutedEventArgs e)
        {
            double value = double.Parse(Display.Text);
            Display.Text = (value / 100).ToString();
        }

        private void Reciprocal_Click(object sender, RoutedEventArgs e)
        {
            double value = double.Parse(Display.Text);
            Display.Text = (1 / value).ToString();
        }

        private void Square_Click(object sender, RoutedEventArgs e)
        {
            double value = double.Parse(Display.Text);
            Display.Text = (value * value).ToString();
        }

        private void SquareRoot_Click(object sender, RoutedEventArgs e)
        {
            double value = double.Parse(Display.Text);
            Display.Text = Math.Sqrt(value).ToString();
        }
        private void UpdateDisplay()
        {
            SettingsModel settings = PersistenceService.LoadSettings();
            bool isDigitGroupingEnabled = settings.IsDigitGroupingEnabled;

            if (isDigitGroupingEnabled)
            {
                Display.Text = NumberFormatter.FormatNumber(Display.Text, isDigitGroupingEnabled);
            }
            else
            {
                Display.Text = NumberFormatter.RemoveSeparators(Display.Text);
            }
        }

    }
}
