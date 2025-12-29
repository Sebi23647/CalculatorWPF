//using System;
//using System.Collections.ObjectModel;
//using System.ComponentModel;
//using System.Windows.Input;
//using CalculatorWPF.Helpers;

//namespace CalculatorWPF.ViewModels
//{
//    public class MemoryViewModel : INotifyPropertyChanged
//    {
//        private double? memoryValue;
//        private ObservableCollection<double> memoryStack;
//        private string memoryDisplay;

//        public MemoryViewModel()
//        {
//            memoryStack = new ObservableCollection<double>();
//            MemoryClearCommand = new RelayCommand(MemoryClear);
//            MemoryRecallCommand = new RelayCommand(MemoryRecall);
//            MemoryAddCommand = new RelayCommand(MemoryAdd);
//            MemorySubtractCommand = new RelayCommand(MemorySubtract);
//            MemoryStoreCommand = new RelayCommand(MemoryStore);
//            MemoryShowCommand = new RelayCommand(MemoryShow);
//        }

//        public double? MemoryValue
//        {
//            get => memoryValue;
//            set
//            {
//                memoryValue = value;
//                OnPropertyChanged(nameof(MemoryValue));
//            }
//        }

//        public string MemoryDisplay
//        {
//            get => memoryDisplay;
//            set
//            {
//                memoryDisplay = value;
//                OnPropertyChanged(nameof(MemoryDisplay));
//            }
//        }

//        public ObservableCollection<double> MemoryStack
//        {
//            get => memoryStack;
//        }

//        public ICommand MemoryClearCommand { get; }
//        public ICommand MemoryRecallCommand { get; }
//        public ICommand MemoryAddCommand { get; }
//        public ICommand MemorySubtractCommand { get; }
//        public ICommand MemoryStoreCommand { get; }
//        public ICommand MemoryShowCommand { get; }

//        private void MemoryClear(object parameter)
//        {
//            MemoryValue = null;
//            MemoryStack.Clear();
//            MemoryDisplay = string.Empty;
//        }

//        private void MemoryRecall(object parameter)
//        {
//            if (MemoryValue.HasValue)
//            {
//                MemoryDisplay = MemoryValue.Value.ToString();
//            }
//        }

//        private void MemoryAdd(object parameter)
//        {
//            if (double.TryParse(parameter.ToString(), out double value))
//            {
//                MemoryValue = (MemoryValue ?? 0) + value;
//                MemoryStack.Add(MemoryValue.Value);
//            }
//        }

//        private void MemorySubtract(object parameter)
//        {
//            if (double.TryParse(parameter.ToString(), out double value))
//            {
//                MemoryValue = (MemoryValue ?? 0) - value;
//                MemoryStack.Add(MemoryValue.Value);
//            }
//        }

//        private void MemoryStore(object parameter)
//        {
//            if (double.TryParse(parameter.ToString(), out double value))
//            {
//                MemoryValue = value;
//                MemoryStack.Add(value);
//            }
//        }

//        private void MemoryShow(object parameter)
//        {
//            MemoryDisplay = string.Join(", ", MemoryStack);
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
//using System.Collections.ObjectModel;
//using System.ComponentModel;
//using System.Windows.Input;

//namespace CalculatorWPF.ViewModels
//{
//    public class MemoryViewModel : INotifyPropertyChanged
//    {
//        private double? memoryValue;
//        private ObservableCollection<double> memoryStack;

//        public MemoryViewModel()
//        {
//            memoryStack = new ObservableCollection<double>();
//            MemoryClearCommand = new RelayCommand(MemoryClear);
//            MemoryRecallCommand = new RelayCommand(MemoryRecall);
//            MemoryAddCommand = new RelayCommand(MemoryAdd);
//            MemorySubtractCommand = new RelayCommand(MemorySubtract);
//            MemoryStoreCommand = new RelayCommand(MemoryStore);
//            MemoryShowCommand = new RelayCommand(MemoryShow);
//        }

//        public double? MemoryValue
//        {
//            get => memoryValue;
//            set
//            {
//                memoryValue = value;
//                OnPropertyChanged(nameof(MemoryValue));
//            }
//        }

//        public ObservableCollection<double> MemoryStack
//        {
//            get => memoryStack;
//        }

//        public ICommand MemoryClearCommand { get; }
//        public ICommand MemoryRecallCommand { get; }
//        public ICommand MemoryAddCommand { get; }
//        public ICommand MemorySubtractCommand { get; }
//        public ICommand MemoryStoreCommand { get; }
//        public ICommand MemoryShowCommand { get; }

//        private void MemoryClear(object parameter)
//        {
//            MemoryValue = null;
//            MemoryStack.Clear();
//        }

//        private void MemoryRecall(object parameter)
//        {
//            if (MemoryValue.HasValue)
//            {
//                // Afișează valoarea din memorie
//            }
//        }

//        private void MemoryAdd(object parameter)
//        {
//            if (double.TryParse(parameter.ToString(), out double value))
//            {
//                MemoryValue = (MemoryValue ?? 0) + value;
//                MemoryStack.Add(MemoryValue.Value);
//            }
//        }

//        private void MemorySubtract(object parameter)
//        {
//            if (double.TryParse(parameter.ToString(), out double value))
//            {
//                MemoryValue = (MemoryValue ?? 0) - value;
//                MemoryStack.Add(MemoryValue.Value);
//            }
//        }

//        private void MemoryStore(object parameter)
//        {
//            if (double.TryParse(parameter.ToString(), out double value))
//            {
//                MemoryValue = value;
//                MemoryStack.Add(value);
//            }
//        }

//        private void MemoryShow(object parameter)
//        {
//            // Afișează stiva de valori stocate în memorie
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