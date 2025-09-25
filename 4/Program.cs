using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    class GPU
    { 
        public string Name { get; set; }
        public int ReleaseYear { get; set; }
        public int Price { get; set; }
        public int QVRAM { get; set; }
        public string TVRAM { get; set; }
        public int TDP { get; set; }

        public int QSell { get; set; }

        public GPU(string name, int releaseYear, int price)
        {
            Name = name;
            ReleaseYear = releaseYear;
            Price = price;
        }
    }
    static void Main()
    {
        // 1. Создаём новую книгу Excel
        var workbook = new XLWorkbook();

        /* 2. Добавляем новый лист
        var worksheet = workbook.Worksheets.Add("Данные");
        Dictionary<int, string > h = new Dictionary<int, string>();
        // 3. Заполняем ячейки
        worksheet.Cell($"A{1}").Value = "Название";
        worksheet.Cell($"B{1}").Value = "Дата выпуска";
        for (int i = 1; i < 1000; i+=2)
        {
           
            worksheet.Cell($"A{i+1}").Value = "RTX 3070";
            worksheet.Cell($"B{i+1}").Value = 2020;
            worksheet.Cell($"A{i+2}").Value = "RTX 4070";
            worksheet.Cell($"B{i+2}").Value = 2022;
        }

        // 4. Указываем путь к файлу
        string filePath = @"D:\Курса\MyFirstFile3.xlsx";

        // Проверяем, существует ли папка, и создаём её, если нет
        //string directory = Path.GetDirectoryName(filePath);
        //if (!Directory.Exists(directory))
       // {
       //     Directory.CreateDirectory(directory);
       // }

        // 5. Сохраняем файл по новому пути
        workbook.SaveAs(filePath);

       Console.WriteLine($"Файл создан: {Path.GetFullPath(filePath)}");
        */
        var gpuModels = new List<string>
        {
            // NVIDIA GeForce RTX 50 Series
            "NVIDIA GeForce RTX 5090", "NVIDIA GeForce RTX 5080", "NVIDIA GeForce RTX 5070", "NVIDIA GeForce RTX 5060", "NVIDIA GeForce RTX 5050",
            // NVIDIA GeForce RTX 40 Series
            "NVIDIA GeForce RTX 4090", "NVIDIA GeForce RTX 4080", "NVIDIA GeForce RTX 4070", "NVIDIA GeForce RTX 4060", "NVIDIA GeForce RTX 4050",
            // NVIDIA GeForce RTX 30 Series
            "NVIDIA GeForce RTX 3090", "NVIDIA GeForce RTX 3080", "NVIDIA GeForce RTX 3070", "NVIDIA GeForce RTX 3060", "NVIDIA GeForce RTX 3050",
            // NVIDIA GeForce GTX 16 Series
            "NVIDIA GeForce GTX 1660 Ti", "NVIDIA GeForce GTX 1660", "NVIDIA GeForce GTX 1650 Ti", "NVIDIA GeForce GTX 1650", "NVIDIA GeForce GTX 1050 Ti",
            // AMD Radeon RX 9000 Series
            "AMD Radeon RX 9070 XT", "AMD Radeon RX 9060 XT", "AMD Radeon RX 9050 XT", "AMD Radeon RX 9040 XT", "AMD Radeon RX 9030 XT",
            // AMD Radeon RX 7000 Series
            "AMD Radeon RX 7900 XTX", "AMD Radeon RX 7800 XT", "AMD Radeon RX 7700 XT", "AMD Radeon RX 7600 XT", "AMD Radeon RX 7500 XT",
            // AMD Radeon RX 6000 Series
            "AMD Radeon RX 6900 XT", "AMD Radeon RX 6800 XT", "AMD Radeon RX 6700 XT", "AMD Radeon RX 6600 XT", "AMD Radeon RX 6500 XT",
            // Intel Arc A Series
            "Intel Arc A580", "Intel Arc A570", "Intel Arc A560", "Intel Arc A550", "Intel Arc A530",
            // Intel UHD Graphics
            "Intel UHD Graphics 770", "Intel UHD Graphics 750", "Intel UHD Graphics 730", "Intel UHD Graphics 710", "Intel UHD Graphics 700",
            // Прочие модели
            "NVIDIA GeForce GTX 1080 Ti", "NVIDIA GeForce GTX 1070 Ti", "NVIDIA GeForce GTX 1060", "AMD Radeon RX 580", "AMD Radeon RX 570"
            // Добавь сюда другие модели по необходимости
        };

        // 2. Генерация случайных ключей от 1 до 1000
        var random = new Random();
        var keys = Enumerable.Range(1, 1000).OrderBy(x => random.Next()).ToList();

        // 3. Создание хеш-таблицы
        var gpuTable = new Dictionary<int, string>();
        for (int i = 0; i < 1000; i++)
        {
            gpuTable[keys[i]] = gpuModels[i % gpuModels.Count];
        }

        
    }
}
