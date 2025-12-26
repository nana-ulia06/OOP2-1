using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.CompilerServices;
using System.IO.Compression;

namespace lab12
{
    public partial class DUSFileManager
    {
        public string diskName;
        public DUSFileManager(string DiskName)
        {
            diskName = DiskName;
        }
        public void ReadDiskInfo(string diskName, string sourceDir, string extension, string outputDir)
        {
            try
            {
                string inspectDir = Path.Combine(diskName, "DUSInspect");
                if (File.Exists(inspectDir))
                {
                    File.Delete(inspectDir);
                }
                if (!Directory.Exists(inspectDir))
                {
                    Directory.CreateDirectory(inspectDir);
                }

                string dirInfoFile = Path.Combine(inspectDir, "dusdirinfo.txt");
                using (StreamWriter writer = new StreamWriter(dirInfoFile))
                {
                    writer.WriteLine($"Информация о диске {diskName}");

                    writer.WriteLine("Список папок:");
                    foreach (var dir in Directory.GetDirectories(diskName))
                    {
                        writer.WriteLine(dir);
                    }

                    writer.WriteLine("Список файлов:");
                    foreach (var file in Directory.GetFiles(diskName))
                    {
                        writer.WriteLine(file);
                    }
                }

                string copyDirInfoFile = Path.Combine(inspectDir, "dusdirinfo_copy.txt");
                if (File.Exists(copyDirInfoFile))
                {
                    File.Delete(copyDirInfoFile);
                }
                File.Copy(dirInfoFile, copyDirInfoFile);
                File.Delete(dirInfoFile);

                //2
                string filesDir = Path.Combine(outputDir, "DUSFiles");
                Directory.CreateDirectory(filesDir);

                foreach (var file in Directory.GetFiles(sourceDir, extension))
                {
                    string place = Path.Combine(filesDir, Path.GetFileName(file));
                    File.Copy(file, place);
                }

                Directory.Move(filesDir, inspectDir);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public void ArchiveDir(string sourceDir, string archiveDir)
        {
            try
            {
                if (File.Exists(archiveDir))
                {
                    File.Delete(archiveDir); // Удаляем архив, если он уже существует
                }
                ZipFile.CreateFromDirectory(sourceDir, archiveDir);
                Console.WriteLine($"Директория {sourceDir} архивирована в {archiveDir}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при работе с архивированием. {ex.Message}");
            }
        }
        public void ExtractArchiveDir(string archiveDir, string extractDir)
        {
            try
            {
                Directory.CreateDirectory(extractDir);
                ZipFile.ExtractToDirectory(archiveDir, extractDir);
                Console.WriteLine($"Архив {archiveDir} разархивирован в {extractDir}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при работе с разархивированием. {ex.Message}");
            }
        }
    }
}
