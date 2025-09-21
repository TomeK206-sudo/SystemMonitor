using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace SystemMonitor
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.Clear();
            Console.WriteLine("🖥️  Simple System Monitor (Ctrl+C to exit)");
            Console.WriteLine("------------------------------------------");

            try
            {
                using var cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total", true);
                using var memAvailMb = new PerformanceCounter("Memory", "Available MBytes", true);

                _ = cpuCounter.NextValue();  // warm-up
                await Task.Delay(1000);

                while (true)
                {
                    float cpu = cpuCounter.NextValue();          // %
                    float availMb = memAvailMb.NextValue();      // MB
                    long procMemMb = Process.GetCurrentProcess().WorkingSet64 / (1024 * 1024);

                    Console.WriteLine($"[{DateTime.Now:T}] CPU: {cpu,6:0.0}% | Avail RAM: {availMb,6:0} MB | App RAM: {procMemMb,4} MB");
                    await Task.Delay(1000);
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nError while starting counters:");
                Console.ResetColor();
                Console.WriteLine(ex.ToString());
                Console.WriteLine("\nTip: Make sure you targeted net8.0-windows and installed the package:");
                Console.WriteLine("  dotnet add package System.Diagnostics.PerformanceCounter");
            }
        }
    }
}
