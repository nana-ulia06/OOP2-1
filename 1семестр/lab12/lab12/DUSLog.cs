using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace lab12
{
    public partial class DUSLog
    {
        public static string logFile = "duslogfile.txt";
        public static void WriteLog(string action, string message)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(logFile, true))
                {
                    sw.WriteLine($"{DateTime.Now}: {action} - {message}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при работе с WriteLog: {ex.Message}");
            }
        }
        public static void ReadLog()
        {
            try
            {
                Console.WriteLine(File.ReadAllText(logFile));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Лог-файл не найден");
            }
        }
        public static void SearchLog(string search)
        {
            try
            {
                foreach (var line in File.ReadAllLines(logFile))
                {
                    if (line.Contains(search))
                    {
                        Console.WriteLine(line);
                    }
                    
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Лог-файл не найден");
            }
        }
        public static void ClearOldLogs()
        {
            try
            {
                var hour = DateTime.Now.Hour;
                var hourLogs = File.ReadAllLines(logFile).Where(log => DateTime.Now.Hour == hour);

                File.WriteAllLines(logFile, hourLogs);
                
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        //6
        public static int CountOfFiles()
        {
            try
            {
                return File.ReadAllLines(logFile).Count();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при подсчете записей: {ex.Message}");
                return 0;
            }
        }
    }
}
