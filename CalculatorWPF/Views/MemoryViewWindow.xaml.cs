using System.Windows;
using System.Windows.Controls;
using CalculatorWPF.Models;

namespace CalculatorWPF.Views
{
    public partial class MemoryViewWindow : Window
    {
        private MemoryModel memoryModel;

        public MemoryViewWindow(MemoryModel memoryModel)
        {
            InitializeComponent();
            this.memoryModel = memoryModel;
            MemoryList.ItemsSource = memoryModel.MemoryCollection;
            memoryModel.PropertyChanged += MemoryModel_PropertyChanged;
        }

        private void MemoryModel_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(MemoryModel.MemoryCollection))
            {
                (Application.Current.MainWindow as MainWindow).UpdateMemoryButtons();
            }
        }

        private void MemoryClear_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null && button.Tag != null)
            {
                if (double.TryParse(button.Tag.ToString(), out double value))
                {
                    memoryModel.ClearMemory(value);
                }
            }
        }

        private void MemoryAdd_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null && button.Tag != null)
            {
                if (double.TryParse(button.Tag.ToString(), out double value))
                {
                    double textBoxValue = double.Parse((Application.Current.MainWindow as MainWindow).GetDisplayText());
                    memoryModel.AddToMemory(value, textBoxValue);
                }
            }
        }

        private void MemorySubtract_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null && button.Tag != null)
            {
                if (double.TryParse(button.Tag.ToString(), out double value))
                {
                    double textBoxValue = double.Parse((Application.Current.MainWindow as MainWindow).GetDisplayText());
                    memoryModel.SubtractFromMemory(value, textBoxValue);
                }
            }
        }
    }
}