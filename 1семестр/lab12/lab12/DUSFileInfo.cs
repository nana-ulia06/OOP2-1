using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace lab12
{
    public partial class DUSFileInfo
    {
        public string fileName;
        public DUSFileInfo(string FileName)
        {
            fileName = FileName;
        }
        public void GetFullwayToFile()
        {
            try
            {
                Console.WriteLine($"Полный путь: {Path.GetFullPath(fileName)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Нет такого файла {ex.Message}");
            }
        }
        public void GetParams()
        {
            FileInfo fileInfo = new FileInfo(fileName);
            try
            {
                Console.WriteLine($"Имя файла: {fileInfo.Name}");
                Console.WriteLine($"Размер файла: {fileInfo.Length}");
                Console.WriteLine($"расширение файла: {fileInfo.Extension}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Нет такого файла {ex.Message}");
            }
        }
        public void GetDates()
        {
            FileInfo fileInfo = new FileInfo(fileName);
            try
            {
                Console.WriteLine($"Дата изменения файла: {fileInfo.LastWriteTime}");
                Console.WriteLine($"Дата создания файла: {fileInfo.CreationTime}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Нет такого файла {ex.Message}");
            }
        }
    }
}
