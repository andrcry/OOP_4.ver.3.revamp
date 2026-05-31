using System;
using System.IO;

namespace Lab4_Version3
{
    public class Service
    {
        // ЗАУВАЖЕННЯ 2: Усі поля тепер СУВОРО приватні
        private string _role = "Технічний посередник: забезпечує обмін даними, введення/виведення, зберігає дані";
        private string _outputFormat = "TXT";
        private string _filePath = "Data.txt";
        private string _dataToProcess = string.Empty;

        // Публічні властивості лише для доступу до приватних полів
        public string Role { get => _role; }
        public string OutputFormat { get => _outputFormat; set => _outputFormat = value; }
        public string FilePath { get => _filePath; set => _filePath = value; }
        public string DataToProcess { get => _dataToProcess; set => _dataToProcess = value; }

        public void PrintMessage(string message)
        {
            Console.WriteLine(message);
        }

        public string ReadString(string prompt)
        {
            Console.Write(prompt + ": ");
            return Console.ReadLine() ?? string.Empty;
        }

        public int ReadInt(string prompt)
        {
            Console.Write(prompt + ": ");
            if (int.TryParse(Console.ReadLine(), out int result))
            {
                return result;
            }
            return 0;
        }

        public void WriteToFile(string data)
        {
            DataToProcess = data;
            using (StreamWriter writer = new StreamWriter(FilePath, true))
            {
                writer.WriteLine($"[{DateTime.Now}] {DataToProcess}");
            }
        }

        public void ReadFromFile()
        {
            if (File.Exists(FilePath))
            {
                string content = File.ReadAllText(FilePath);
                PrintMessage("\n--- Прочитано з файлу ---");
                PrintMessage(content);
            }
        }
    }
}