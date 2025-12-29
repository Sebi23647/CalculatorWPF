using System;

namespace CalculatorWPF.Models
{
    public class SettingsModel
    {
        public bool IsDigitGroupingEnabled { get; set; }
        public string CalculatorMode { get; set; }
        public string ProgrammerBase { get; set; }

        public SettingsModel()
        {
            IsDigitGroupingEnabled = true;
            CalculatorMode = "Standard";
            ProgrammerBase = "DEC";
        }
    }
}


