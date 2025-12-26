using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace lab12
{
    public partial class DUSDiskInfo
    {
        public void GetFreeMemoryInfo()
        {
            try
            {
                foreach (var disk in DriveInfo.GetDrives())
                {
                    Console.WriteLine($"Диск: {disk.Name}");
                    Console.WriteLine($"Свободное имя на диске: {disk.AvailableFreeSpace}");
                    Console.WriteLine();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении информации о свободном месте: {ex.Message}");
            }
        }
        public void GetFileSystemInfo()
        {
            try
            {
                foreach (var disk in DriveInfo.GetDrives())
                {
                    Console.WriteLine($"Диск: {disk.Name}");
                    Console.WriteLine($"Файловая система: {disk.DriveFormat}");
                    Console.WriteLine();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении информации про файловую систему. {ex.Message}");
            }
        }
        public void DiskInfo()
        {
            try
            {
                foreach (var disk in DriveInfo.GetDrives().Where(d => d.IsReady))
                {
                    Console.WriteLine($"Диск: {disk.Name}");
                    Console.WriteLine($"Объем: {disk.TotalSize}");
                    Console.WriteLine($"Доступный объем {disk.AvailableFreeSpace}");
                    Console.WriteLine($"Метка тома: {disk.VolumeLabel}");
                    Console.WriteLine();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении информации про диск. {ex.Message}");
            }
        }
    }
}
