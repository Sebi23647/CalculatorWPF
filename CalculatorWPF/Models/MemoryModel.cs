using System.Collections.ObjectModel;
using System.ComponentModel;

namespace CalculatorWPF.Models
{
    public class MemoryModel : INotifyPropertyChanged
    {
        private ObservableCollection<double> memory;

        public event PropertyChangedEventHandler PropertyChanged;

        public MemoryModel()
        {
            memory = new ObservableCollection<double>();
            memory.CollectionChanged += (s, e) => OnPropertyChanged(nameof(MemoryCollection));
        }

        public ObservableCollection<double> MemoryCollection
        {
            get { return memory; }
        }

        public void ClearMemory(double value)
        {
            if (memory.Contains(value))
            {
                memory.Remove(value);
                OnPropertyChanged(nameof(MemoryCollection)); 
            }
        }

        public double? RecallMemory()
        {
            if (memory.Count > 0)
            {
                return memory[0];
            }
            return null;
        }

        public void AddToMemory(double value, double addValue)
        {
            int index = memory.IndexOf(value);
            if (index >= 0)
            {
                memory[index] += addValue;
                OnPropertyChanged(nameof(MemoryCollection));
            }
        }
        public void SubtractFromMemory(double value, double subtractValue)
        {
            int index = memory.IndexOf(value);
            if (index >= 0)
            {
                memory[index] -= subtractValue;
                OnPropertyChanged(nameof(MemoryCollection)); 
            }
        }

        public void AddToMemory(double addValue)
        {
            if (memory.Count > 0)
            {
                memory[0] += addValue;
            }
            else
            {
                memory.Add(addValue);
            }
            OnPropertyChanged(nameof(MemoryCollection));
        }

        public void SubtractFromMemory(double subtractValue)
        {
            if (memory.Count > 0)
            {
                memory[0] -= subtractValue;
            }
            else
            {
                memory.Add(-subtractValue);
            }
            OnPropertyChanged(nameof(MemoryCollection));
        }

        //public void StoreInMemory(double value)
        //{
        //    memory.Add(value);

        //    OnPropertyChanged(nameof(MemoryCollection)); 
        //}

        public void StoreInMemory(double value)
        {
            memory.Insert(0, value); 
            OnPropertyChanged(nameof(MemoryCollection));
        }

        public ObservableCollection<double> GetMemoryStack()
        {
            return memory;
        }

        public bool HasMemory()
        {
            return memory.Count > 0;
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
