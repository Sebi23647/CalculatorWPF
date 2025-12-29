using System;
using System.IO;
using System.Xml.Serialization;
using CalculatorWPF.Models;

namespace CalculatorWPF.Services
{
    public static class PersistenceService
    {
        //private const string SettingsFilePath = "C:\\Users\\PC\\OneDrive\\Desktop\\Facultate\\Anul 2\\Semestrul 2\\MAP\\Tema1\\CalculatorWPF\\CalculatorWPF\\settings.xml";
        private const string SettingsFilePath = "D:\\FacultateImportantProjects\\An2\\Semestrul 2\\MAP\\Tema1\\CalculatorWPF\\CalculatorWPF\\settings.xml";

        public static void SaveSettings(SettingsModel settings)
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(SettingsModel));
                using (StreamWriter writer = new StreamWriter(SettingsFilePath))
                {
                    serializer.Serialize(writer, settings);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving settings: {ex.Message}");
            }
        }

        public static SettingsModel LoadSettings()
        {
            if (File.Exists(SettingsFilePath))
            {
                try
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(SettingsModel));
                    using (StreamReader reader = new StreamReader(SettingsFilePath))
                    {
                        return (SettingsModel)serializer.Deserialize(reader);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading settings: {ex.Message}");
                }
            }
            return new SettingsModel();
        }
    }
}
