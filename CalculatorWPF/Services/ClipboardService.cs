using System;

namespace CalculatorWPF.Services
{
    public static class ClipboardService
    {
        private static string clipboardText = string.Empty;

        public static void CopyToClipboard(string text)
        {
            if (!string.IsNullOrEmpty(text))
            {
                clipboardText = text;
            }
        }

        public static string PasteFromClipboard()
        {
            return clipboardText;
        }

        public static void ClearClipboard()
        {
            clipboardText = string.Empty;
        }
    }
}

