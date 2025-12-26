using System;
using System.Diagnostics;
using System.Reflection;
using System.Threading;
using System.Timers;

namespace lab14
{
    public class Program
    {
        //Timer
        static System.Threading.Timer? timer;
        static int counter = -1;
        static bool timerPause = false;
        static bool timerStop = false;
        static ManualResetEvent pauseEvent = new ManualResetEvent(true);
        static void TimerCall(object? state)
        {
            pauseEvent.WaitOne();
            counter++;
            Console.WriteLine(counter);
        }
        static void TimerPause()
        {
            if (timerPause) { Console.WriteLine("already pause"); return; }

            pauseEvent.Reset();
            timerPause = true;
            Console.WriteLine("pause");
        }
        static void TimerResume()
        {
            if (!timerPause) { Console.WriteLine("timer is working"); return; }

            pauseEvent.Set();
            timerPause = false;
            Console.WriteLine("not pause");
        }
        static void TimerStop()
        {
            timerStop = true;
            timer.Dispose();
            Console.WriteLine("timer is stopped");
            return;
        }

        static Thread myThread0;
        static int n = 0;
        static bool pause = false;
        static bool stop = false;
        static void Print() 
        {
            for (int i = 0; i < n; i++)
            {
                if (stop) break;
                while (pause) Thread.Sleep(100);

                Console.WriteLine(i);
                Thread.Sleep(500);
            }
            Console.WriteLine("thread is ended");
        }

        static AutoResetEvent evenReady = new AutoResetEvent(true);
        static AutoResetEvent oddReady = new AutoResetEvent(false);
        static string fileName = "numbers.txt";
        static void PrintOne(object? chObj)
        {
            int ch = (int)chObj!;
            for (int i=0;i<50;i++)
            {
                if (i%2==0)
                {
                    if (ch == 2) evenReady.WaitOne();

                    Console.WriteLine($"Четное {i}");
                    File.AppendAllText(fileName, $"Четное {i}");

                    if (ch == 2) oddReady.Set();
                    Thread.Sleep(300);
                }
            }
        }
        static void PrintTwo(object? chObj)
        {
            int ch = (int)chObj!;
            for (int i = 1; i < 50; i+=2)
            {
                if (ch == 2) oddReady.WaitOne();

                Console.WriteLine($"Нечетное {i}");
                File.AppendAllText(fileName, $"Нечетное {i}");

                if (ch == 2) evenReady.Set();
                Thread.Sleep(700);
            }
        }
        static void Main(string[] args)
        {
            string filePath = "Processes.txt";

            using (StreamWriter sw = new StreamWriter(filePath))
            {
                Process[] processes = Process.GetProcesses();
                Console.WriteLine("info about process");
                sw.WriteLine("info about process");

                foreach (Process process in processes)
                {
                    try
                    {
                        int id = process.Id;
                        string name = process.ProcessName;
                        var priority = process.BasePriority.ToString();
                        string time = process.StartTime.ToString();
                        bool currentState = process.Responding;

                        if (currentState == true)
                        {
                            Console.WriteLine("it's running right now");
                        }
                        else
                        {
                            Console.WriteLine("it isn't running right now");
                        }

                        string allTime = process.TotalProcessorTime.ToString();
                        Console.WriteLine($"{id}, {name}, {priority}, {time}, {currentState}, {allTime}.");
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("error");
                        sw.WriteLine("error");
                    }
                }
            }

            //2
            AppDomain appDomain = AppDomain.CurrentDomain;
            Console.WriteLine();
            Console.WriteLine(appDomain.FriendlyName);
            Console.WriteLine(appDomain.GetAssemblies());
            Console.WriteLine(appDomain.SetupInformation);

            /*AppDomain newAppDomain = AppDomain.CreateDomain("newAppDomain");
            string assemblyPath = @"lab14.exe";
            newAppDomain.Load(AssemblyName.GetAssemblyName(assemblyPath));
            Console.WriteLine($"assembly {assemblyPath} was loaded to domain {newAppDomain.FriendlyName}");
            AppDomain.Unload(appDomain);
            Console.WriteLine($"unload new doamin");*/

            try
            {
                string assemblyPath = @"lab14.exe";
                appDomain.Load(AssemblyName.GetAssemblyName(assemblyPath));
                Console.WriteLine();
                Console.WriteLine($"assembly {assemblyPath} was loaded to domain {appDomain.FriendlyName}");

                AppDomain.Unload(appDomain);
                Console.WriteLine();
                Console.WriteLine($"unload new doamin");
            } catch (Exception e)
            {
                Console.WriteLine("error");
            }

            //3
            Console.Write("\ninput n = ");
            var k = Console.ReadLine();
            if (!int.TryParse(k, out n) || n <= 0)
            {
                return;
            }

            Thread myThread = new Thread(Print);
            myThread.Start();

            while (myThread.IsAlive)
            {
                Console.WriteLine($"{myThread.ThreadState}, {myThread.Name}, {myThread.Priority}, {myThread.ManagedThreadId}");
                Console.WriteLine("[P]ause, [R]esume, [S]top");
                var choise = Console.ReadKey(true).KeyChar;

                if (choise == 'P' || choise == 'p')
                {
                    pause = true;
                    Console.WriteLine("thread is paused");
                } 
                else if (choise == 'R' || choise == 'r')
                {
                    pause = false;
                    Console.WriteLine("thread isn't paused");
                }
                else if (choise == 'S' || choise == 's')
                {
                    stop = true;
                    myThread.Join();
                    Console.WriteLine("thread is stopped");
                    return;
                }
            }

            //4
            File.WriteAllText(fileName, "");

            Thread myThread2 = new Thread(PrintOne)
            {
                Priority = ThreadPriority.Highest
            };
            Thread myThread3 = new Thread(PrintTwo)
            {
                Priority = ThreadPriority.Lowest
            };

            Console.WriteLine("choose who is first");
            Console.WriteLine("1. четные, потом нечетные");
            Console.WriteLine("2. одно четное, одно нечетное");

            int ch = int.Parse(Console.ReadLine());

            myThread2.Start(ch);
            myThread3.Start(ch);

            myThread2.Join();
            myThread3.Join();

            //5
            /*Console.WriteLine("< - - timer - - >");
            Console.WriteLine("[P]ause, [R]esume, [S]top");

            timer = new System.Threading.Timer(TimerCall, null, 0, 1000);

            while (true)
            {
                var x = Console.ReadKey(true).Key;

                switch (x)
                {
                    case ConsoleKey.P: TimerPause(); break;
                    case ConsoleKey.R: TimerResume(); break;
                    case ConsoleKey.S: TimerStop(); break;
                }
            }*/
        }
    }
}