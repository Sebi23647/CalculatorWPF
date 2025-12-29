//using System;
//using System.ComponentModel;
//using System.Windows.Input;
//using CalculatorWPF.Helpers;

//namespace CalculatorWPF.ViewModels
//{
//    public class CalculatorViewModel : INotifyPropertyChanged
//    {
//        private string display;
//        private string currentOperation;
//        private double? firstOperand;
//        private double? secondOperand;
//        private double? memory;

//        public CalculatorViewModel()
//        {
//            Display = "0";
//            ClearCommand = new RelayCommand(Clear);
//            ClearEntryCommand = new RelayCommand(ClearEntry);
//            BackspaceCommand = new RelayCommand(Backspace);
//            MemoryClearCommand = new RelayCommand(MemoryClear);
//            MemoryRecallCommand = new RelayCommand(MemoryRecall);
//            MemoryAddCommand = new RelayCommand(MemoryAdd);
//            MemorySubtractCommand = new RelayCommand(MemorySubtract);
//            NumberCommand = new RelayCommand(Number);
//            DecimalCommand = new RelayCommand(Decimal);
//            OperatorCommand = new RelayCommand(Operator);
//            EqualsCommand = new RelayCommand(Equals);
//            PlusMinusCommand = new RelayCommand(PlusMinus);
//        }

//        public string Display
//        {
//            get => display;
//            set
//            {
//                display = value;
//                OnPropertyChanged(nameof(Display));
//            }
//        }

//        public ICommand ClearCommand { get; }
//        public ICommand ClearEntryCommand { get; }
//        public ICommand BackspaceCommand { get; }
//        public ICommand MemoryClearCommand { get; }
//        public ICommand MemoryRecallCommand { get; }
//        public ICommand MemoryAddCommand { get; }
//        public ICommand MemorySubtractCommand { get; }
//        public ICommand NumberCommand { get; }
//        public ICommand DecimalCommand { get; }
//        public ICommand OperatorCommand { get; }
//        public ICommand EqualsCommand { get; }
//        public ICommand PlusMinusCommand { get; }

//        private void Clear(object parameter)
//        {
//            Display = "0";
//            currentOperation = null;
//            firstOperand = null;
//            secondOperand = null;
//        }

//        private void ClearEntry(object parameter)
//        {
//            Display = "0";
//        }

//        private void Backspace(object parameter)
//        {
//            if (Display.Length > 1)
//                Display = Display.Substring(0, Display.Length - 1);
//            else
//                Display = "0";
//        }

//        private void MemoryClear(object parameter)
//        {
//            memory = null;
//        }

//        private void MemoryRecall(object parameter)
//        {
//            if (memory.HasValue)
//                Display = memory.Value.ToString();
//        }

//        private void MemoryAdd(object parameter)
//        {
//            if (double.TryParse(Display, out double value))
//                memory = (memory ?? 0) + value;
//        }

//        private void MemorySubtract(object parameter)
//        {
//            if (double.TryParse(Display, out double value))
//                memory = (memory ?? 0) - value;
//        }

//        private void Number(object parameter)
//        {
//            if (Display == "0")
//                Display = parameter.ToString();
//            else
//                Display += parameter.ToString();
//        }

//        private void Decimal(object parameter)
//        {
//            if (!Display.Contains("."))
//                Display += ".";
//        }

//        private void Operator(object parameter)
//        {
//            if (double.TryParse(Display, out double value))
//            {
//                firstOperand = value;
//                currentOperation = parameter.ToString();
//                Display = "0";
//            }
//        }

//        private void Equals(object parameter)
//        {
//            if (firstOperand.HasValue && double.TryParse(Display, out double value))
//            {
//                secondOperand = value;
//                switch (currentOperation)
//                {
//                    case "+":
//                        Display = (firstOperand + secondOperand).ToString();
//                        break;
//                    case "-":
//                        Display = (firstOperand - secondOperand).ToString();
//                        break;
//                    case "*":
//                        Display = (firstOperand * secondOperand).ToString();
//                        break;
//                    case "/":
//                        Display = secondOperand == 0 ? "Error" : (firstOperand / secondOperand).ToString();
//                        break;
//                    case "%":
//                        Display = (firstOperand % secondOperand).ToString();
//                        break;
//                    case "√":
//                        Display = (Math.Sqrt(firstOperand.Value)).ToString();
//                        break;
//                    case "^2":
//                        Display = (Math.Pow(firstOperand.Value, 2)).ToString();
//                        break;
//                    case "1/x":
//                        Display = firstOperand == 0 ? "Error" : (1 / firstOperand.Value).ToString();
//                        break;
//                }
//                firstOperand = null;
//                secondOperand = null;
//                currentOperation = null;
//            }
//        }

//        private void PlusMinus(object parameter)
//        {
//            if (double.TryParse(Display, out double value))
//                Display = (-value).ToString();
//        }

//        public event PropertyChangedEventHandler PropertyChanged;

//        protected virtual void OnPropertyChanged(string propertyName)
//        {
//            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
//        }
//    }
//}

//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System;
//using System.ComponentModel;
//using System.Windows.Input;

//namespace CalculatorWPF.ViewModels
//{
//    public class CalculatorViewModel : INotifyPropertyChanged
//    {
//        private string display;
//        private string currentOperation;
//        private double? firstOperand;
//        private double? secondOperand;
//        private double? memory;

//        public CalculatorViewModel()
//        {
//            Display = "0";
//            ClearCommand = new RelayCommand(Clear);
//            ClearEntryCommand = new RelayCommand(ClearEntry);
//            BackspaceCommand = new RelayCommand(Backspace);
//            MemoryClearCommand = new RelayCommand(MemoryClear);
//            MemoryRecallCommand = new RelayCommand(MemoryRecall);
//            MemoryAddCommand = new RelayCommand(MemoryAdd);
//            MemorySubtractCommand = new RelayCommand(MemorySubtract);
//            NumberCommand = new RelayCommand(Number);
//            DecimalCommand = new RelayCommand(Decimal);
//            OperatorCommand = new RelayCommand(Operator);
//            EqualsCommand = new RelayCommand(Equals);
//            PlusMinusCommand = new RelayCommand(PlusMinus);
//        }

//        public string Display
//        {
//            get => display;
//            set
//            {
//                display = value;
//                OnPropertyChanged(nameof(Display));
//            }
//        }

//        public ICommand ClearCommand { get; }
//        public ICommand ClearEntryCommand { get; }
//        public ICommand BackspaceCommand { get; }
//        public ICommand MemoryClearCommand { get; }
//        public ICommand MemoryRecallCommand { get; }
//        public ICommand MemoryAddCommand { get; }
//        public ICommand MemorySubtractCommand { get; }
//        public ICommand NumberCommand { get; }
//        public ICommand DecimalCommand { get; }
//        public ICommand OperatorCommand { get; }
//        public ICommand EqualsCommand { get; }
//        public ICommand PlusMinusCommand { get; }

//        private void Clear(object parameter)
//        {
//            Display = "0";
//            currentOperation = null;
//            firstOperand = null;
//            secondOperand = null;
//        }

//        private void ClearEntry(object parameter)
//        {
//            Display = "0";
//        }

//        private void Backspace(object parameter)
//        {
//            if (Display.Length > 1)
//                Display = Display.Substring(0, Display.Length - 1);
//            else
//                Display = "0";
//        }

//        private void MemoryClear(object parameter)
//        {
//            memory = null;
//        }

//        private void MemoryRecall(object parameter)
//        {
//            if (memory.HasValue)
//                Display = memory.Value.ToString();
//        }

//        private void MemoryAdd(object parameter)
//        {
//            if (double.TryParse(Display, out double value))
//                memory = (memory ?? 0) + value;
//        }

//        private void MemorySubtract(object parameter)
//        {
//            if (double.TryParse(Display, out double value))
//                memory = (memory ?? 0) - value;
//        }

//        private void Number(object parameter)
//        {
//            if (Display == "0")
//                Display = parameter.ToString();
//            else
//                Display += parameter.ToString();
//        }

//        private void Decimal(object parameter)
//        {
//            if (!Display.Contains("."))
//                Display += ".";
//        }

//        private void Operator(object parameter)
//        {
//            if (double.TryParse(Display, out double value))
//            {
//                firstOperand = value;
//                currentOperation = parameter.ToString();
//                Display = "0";
//            }
//        }

//        private void Equals(object parameter)
//        {
//            if (firstOperand.HasValue && double.TryParse(Display, out double value))
//            {
//                secondOperand = value;
//                switch (currentOperation)
//                {
//                    case "+":
//                        Display = (firstOperand + secondOperand).ToString();
//                        break;
//                    case "-":
//                        Display = (firstOperand - secondOperand).ToString();
//                        break;
//                    case "*":
//                        Display = (firstOperand * secondOperand).ToString();
//                        break;
//                    case "/":
//                        Display = secondOperand == 0 ? "Error" : (firstOperand / secondOperand).ToString();
//                        break;
//                    case "%":
//                        Display = (firstOperand % secondOperand).ToString();
//                        break;
//                    case "√":
//                        Display = (Math.Sqrt(firstOperand.Value)).ToString();
//                        break;
//                    case "^2":
//                        Display = (Math.Pow(firstOperand.Value, 2)).ToString();
//                        break;
//                    case "1/x":
//                        Display = firstOperand == 0 ? "Error" : (1 / firstOperand.Value).ToString();
//                        break;
//                }
//                firstOperand = null;
//                secondOperand = null;
//                currentOperation = null;
//            }
//        }

//        private void PlusMinus(object parameter)
//        {
//            if (double.TryParse(Display, out double value))
//                Display = (-value).ToString();
//        }

//        public event PropertyChangedEventHandler PropertyChanged;

//        protected virtual void OnPropertyChanged(string propertyName)
//        {
//            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
//        }
//    }
//}

//    public class RelayCommand : ICommand
//    {
//        private readonly Action<object> execute;
//        private readonly Predicate<object> canExecute;

//        public RelayCommand(Action<object> execute, Predicate<object> canExecute = null)
//        {
//            this.execute = execute;
//            this.canExecute = canExecute;
//        }

//        public bool CanExecute(object parameter)
//        {
//            return canExecute == null || canExecute(parameter);
//        }

//        public void Execute(object parameter)
//        {
//            execute(parameter);
//        }

//        public event EventHandler CanExecuteChanged
//        {
//            add => CommandManager.RequerySuggested += value;
//            remove => CommandManager.RequerySuggested -= value;
//        }
//    }
//}