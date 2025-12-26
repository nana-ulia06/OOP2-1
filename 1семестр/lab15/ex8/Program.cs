using System;
using System.Threading.Tasks;

namespace AsyncAwait
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Начало выполнения программы.");

            await PerformLongRunningTask();

            Console.WriteLine("Программа завершена.");
        }
        static async Task PerformLongRunningTask()
        {
            Console.WriteLine("Запуск длительной операции.");

            // Имитация длительной операции с помощью Task.Delay
            await Task.Delay(3000);

            Console.WriteLine("Длительная операция завершена.");
        }
    }
}