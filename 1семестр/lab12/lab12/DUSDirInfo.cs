using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace lab12
{
    public partial class DUSDirInfo
    {
        public string directoryName;
        public DUSDirInfo(string DirectoryName)
        {
            directoryName = DirectoryName;
        }
        public void GetCountOfFiles()
        {
            int countOfFiles = Directory.GetFiles(directoryName).Length;
            try
            {
                Console.WriteLine($"Количество файлов в директории: {countOfFiles}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Нет такого директория. {ex.Message}");
            }
        }
        public void GetCreateDate()
        {
            DateTime createTime = Directory.GetCreationTime(directoryName);
            
            try
            {
                Console.WriteLine($"Дата создания директории: {createTime}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Нет такого директория. {ex.Message}");
            }
        }
        public void GetCountSubDir()
        {
            int countOfSubDir = Directory.GetDirectories(directoryName).Length;
            
            try
            {
                Console.WriteLine($"Количество поддиректориев в директории: {countOfSubDir}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Нет такого директория. {ex.Message}");
            }
        }
        public void GetListParentDir()
        {
            DirectoryInfo parenrDir = Directory.GetParent(directoryName);

            try
            {
                Console.WriteLine($"Родительские директории для {directoryName}:");

                while (parenrDir != null)
                {
                    Console.WriteLine(parenrDir.FullName);
                    parenrDir = parenrDir.Parent;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Нет такого директория. {ex.Message}");
            }
        }
    }
}
