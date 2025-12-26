using System;
using System.IO;
using System.Net.NetworkInformation;

namespace lab12
{
    public static class Program
    {
        static void Main(string[] args)
        {
            //1, 6
            Console.WriteLine("Работа с лог-файлом:");

            DUSLog.WriteLog("Создание", "Создан файл для хранения логов");
            DUSLog.WriteLog("Чтение", "Прочитан список файлов");

            Console.WriteLine("\nСодержимое лога:");
            DUSLog.ReadLog();

            Console.WriteLine("Поиск по ключевому слову 'Чтение':");
            DUSLog.SearchLog("Чтение");

            Console.WriteLine($"\nКоличество записей в логе: {DUSLog.CountOfFiles()}");

            Console.WriteLine($"\nОчистка лога, оставляя записи только за текущий час: {DUSLog.CountOfFiles()}");
            DUSLog.ClearOldLogs();

            //2
            var diskInfo = new DUSDiskInfo();

            Console.WriteLine("\nИнформация про диск: ");
            diskInfo.GetFreeMemoryInfo();
            diskInfo.GetFileSystemInfo();
            diskInfo.DiskInfo();

            //3
            var fileInfo = new DUSFileInfo("lab12.txt");

            Console.WriteLine("Информация про файл: ");
            fileInfo.GetFullwayToFile();
            fileInfo.GetParams();
            fileInfo.GetDates();

            //4
            var dirInfo = new DUSDirInfo("C:\\Windows");

            Console.WriteLine("\nИнформация про директорий: ");
            dirInfo.GetCountOfFiles();
            dirInfo.GetCreateDate();
            dirInfo.GetCountSubDir();
            dirInfo.GetListParentDir();

            //5
            string diskName = @"D:\";
            string sourceDir = @"D:\BD";
            string outputDir = @"D:\DUSFiles";
            string extension = "*.txt";
            string archiveDir = @"D:\DUSFiles\DUSFilesArchive.zip";
            string extractDir = @"D:\DUSFiles\ExtractedFiles";

            var fileManager = new DUSFileManager(diskName);

            Console.WriteLine("Чтение информации о диске.");
            fileManager.ReadDiskInfo(diskName, sourceDir, extension, outputDir);

            string filesDir = Path.Combine(outputDir, "DUSInspect", "DUSFiles");

            fileManager.ArchiveDir(sourceDir, archiveDir);
            fileManager.ExtractArchiveDir(archiveDir, extractDir);
        }
    }
}