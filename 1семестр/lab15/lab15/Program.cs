using System;
using System.Collections.Concurrent;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Threading.Tasks;

namespace lab15
{
    class Program
    {
        static List<int> FindNumbers(int limit)
        {
            bool[] isPrime = new bool[limit + 1];
            for (int i = 2; i <= limit; i++)
            {
                isPrime[i] = true;
            }

            for (int i = 2; i * i <= limit; i++)
            {
                if (isPrime[i])
                {
                    for (int j = i * i; j <= limit; j+=i)
                    {
                        isPrime[j] = false;
                    }
                }
            }

            List<int> result = new List<int>();
            for (int i = 2; i <= limit; i++)
            {
                if (isPrime[i])
                {
                    result.Add(i);
                }
            }
            return result;
        }
        static List<int> FindNumbersToken(int limit, CancellationToken token)
        {
            bool[] isPrime = new bool[limit + 1];
            for (int i = 2; i <= limit; i++)
            {
                isPrime[i] = true;
            }

            for (int i = 2; i * i <= limit; i++)
            {
                token.ThrowIfCancellationRequested();
                if (isPrime[i])
                {
                    for (int j = i * i; j <= limit; j += i)
                    {
                        isPrime[j] = false;
                    }
                }
            }

            List<int> result = new List<int>();
            for (int i = 2; i <= limit; i++)
            {
                token.ThrowIfCancellationRequested();
                if (isPrime[i])
                {
                    result.Add(i);
                }
            }
            return result;
        }
        static Random random = new Random();
        static int Calculate(int num)
        {
            Thread.Sleep(random.Next(100, 1000));
            return num * num;
        }
        static int Volume(int a)
        {
            Task.Delay(300).Wait();
            return a * a * a;
        }
        static void PerformTask(string taskName, int delay)
        {
            Console.WriteLine($"{taskName} начата.");
            Task.Delay(delay).Wait();
            Console.WriteLine($"{taskName} завершена.");
        }

        const int providers = 5;
        const int buyers = 10;
        static BlockingCollection<string> sklad = new BlockingCollection<string>();
        static List<Task> StartProviders()
        {
            List<Task> providersTasks = new List<Task>();

            var goodsList = new (string prodName, int Delay)[]
            {
                ("milk", 100),
                ("sugar", 20),
                ("salt", 50),
                ("twix", 300),
                ("bread", 4)
            };
            foreach (var (product, delay) in goodsList)
            {
                providersTasks.Add(Task.Run(() => Goods(product, delay)));
            }

            Task.WhenAll(providersTasks).ContinueWith(t =>
            {
                foreach (var (product, delay) in goodsList)
                {
                    Console.WriteLine($"Поставщик добавил: {product}");
                }
            });

            return providersTasks;
        }
        static void Goods(string item, int delay)
        {
            Thread.Sleep(delay);
            sklad.Add(item);
        }
        static void ShowSklad()
        {
            if (sklad.Count > 0) {
                Console.WriteLine("Товары на складе: ");
                foreach (var s in sklad)
                {
                    Console.WriteLine(s);
                }
            }
            else
            {
                Console.WriteLine("нет товаров");
            }
        }
        static void StartBuyers()
        {
            for (int i = 1; i <= buyers; i++)
            {
                string requestedProduct = "milk"; // Например, все покупатели ищут "молоко"
                int buyerID = i;
                Task.Run(() => BuyGoods(buyerID, requestedProduct));
            }
        }
        static void BuyGoods(int buyerID, string requestedProduct)
        {
            while (true)
            {
                if (sklad.TryTake(out string item) && item == requestedProduct)
                {
                    Console.WriteLine($"Покупатель {buyerID} купил: {item}");
                    ShowSklad();
                    return;
                }
                else
                {
                    if (item != null)
                    {
                        sklad.Add(item);
                    }
                    Console.WriteLine($"Покупатель {buyerID} не нашел '{requestedProduct}' и ушел.");
                    return;
                }

                Thread.Sleep(300); // Имитация времени между попытками покупки
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("ex 1\n");
            const int limit = 1019763;
            const int countOfRuns = 5;
            Stopwatch stopwatch = new Stopwatch();

            for (int run = 1; run < countOfRuns;run++)
            {
                Console.WriteLine($"run number {run}");
                Task<List<int>> task = Task.Run(() => FindNumbers(limit));
                Console.WriteLine($"id of task: {task.Id}");
                stopwatch.Restart();
                while (!task.IsCompleted)
                {
                    Console.WriteLine("task is running");
                    Task.Delay(100).Wait();
                }
                List<int> numbers = task.Result;

                stopwatch.Stop();

                Console.WriteLine($"task is {task.Status}");
                Console.WriteLine($"time od runnig: {stopwatch.ElapsedMilliseconds} ms");
                Console.WriteLine($"coutn of prime numbers: {numbers.Count}");
                Console.WriteLine();
            }

            Console.WriteLine("ex 2\n");
            CancellationTokenSource cts = new CancellationTokenSource();
            CancellationToken token = cts.Token;

            for (int run = 1; run < countOfRuns; run++)
            {
                Console.WriteLine($"run number {run}");
                Task<List<int>> taskWithToken = Task.Run(() => FindNumbersToken(limit, token), token);
                Console.WriteLine($"id of task: {taskWithToken.Id}");
                stopwatch.Restart();
                cts.CancelAfter(50);
                while (!taskWithToken.IsCompleted)
                {
                    if (token.IsCancellationRequested)
                    {
                        Console.WriteLine("taskWithToken cancel");
                        break;
                    }
                    Console.WriteLine("task is running");
                    Task.Delay(100).Wait();
                }
                if (taskWithToken.Status == TaskStatus.Canceled)
                {
                    Console.WriteLine("task is canceled");
                } else
                {
                    List<int> numbers = taskWithToken.Result;

                    stopwatch.Stop();

                    Console.WriteLine($"task is {taskWithToken.Status}");
                    Console.WriteLine($"time od runnig: {stopwatch.ElapsedMilliseconds} ms");
                    Console.WriteLine($"coutn of prime numbers: {numbers.Count}");
                }
                Console.WriteLine();
            }
            
            Console.WriteLine("ex 3\n");
            Task<int> task1 = Task.Run(() => Calculate(15));
            Task<int> task2 = Task.Run(() => Calculate(8));
            Task<int> task3 = Task.Run(() => Calculate(2006));

            Task<int> task4 = Task.WhenAll(task1, task2, task3).ContinueWith(result =>
            {
                int sum = 0;
                foreach (var res in result.Result)
                {
                    sum += res;
                }
                return sum;
            });
            Console.WriteLine($"task4 result: {task4.Result}");

            Console.WriteLine("ex 4\n");
            Task<int> task5 = Task.Run(() => Volume(12));
            Task<int> task6 = Task.Run(() => Volume(15));
            Task<int> continueWithTask = Task.WhenAll(task5, task6).ContinueWith(result =>
            {
                int sumOfVolumes = 0;
                foreach (var res in result.Result)
                    sumOfVolumes += res;
                return sumOfVolumes;
            });
            Console.WriteLine($"continueWithTask result: {continueWithTask.Result}");

            Task<int> getMethodsTask = Task.Run(async () =>
            {
                var results = await Task.WhenAll(task5, task6);
                int sumOfVolumes = 0;
                foreach (var res in results)
                    sumOfVolumes += res;
                return sumOfVolumes;
            });
            Console.WriteLine($"getMethodsTask result: {getMethodsTask.GetAwaiter().GetResult()}");

            Console.WriteLine("\nex 5\n");
            const int arrSize = 1000000;
            const int numOfArr = 3;

            int[][] arrays = new int[numOfArr][];

            for (int i = 0; i < numOfArr; i++)
            {
                arrays[i] = new int[arrSize];
                for (int j = 0; j < arrSize; j++)
                {
                    arrays[i][j] = random.Next(1, 100);
                }
            }

            stopwatch.Start();

            foreach (var array in arrays)
            {
                Array.Sort(array);
            }
            stopwatch.Stop();
            Console.WriteLine($"Время последовательной сортировки: {stopwatch.ElapsedMilliseconds} ms");

            stopwatch.Restart();

            Parallel.ForEach(arrays, array =>
            {
                Array.Sort(array);
            });

            stopwatch.Stop();
            Console.WriteLine($"Время параллельной сортировки: {stopwatch.ElapsedMilliseconds} ms");

            Console.WriteLine("\nex 6\n");
            stopwatch.Start();
            Parallel.Invoke(
                () => PerformTask("task U", 102),
                () => PerformTask("task I", 84),
                () => PerformTask("task L", 100),
                () => PerformTask("task A", 80)
            );

            stopwatch.Stop();
            Console.WriteLine($"time of run all of the tasks: {stopwatch.ElapsedMilliseconds} ms");
            

            Console.WriteLine("\nex 7\n");
            var providerTasks = StartProviders();

            Task.WaitAll(providerTasks.ToArray());
            //sklad.CompleteAdding();
            ShowSklad();

            StartBuyers();
            BuyGoods(2, "milk");

            Console.WriteLine("Склад закрыт.");
        }
    }
}