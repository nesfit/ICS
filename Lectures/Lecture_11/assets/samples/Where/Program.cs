using System.Runtime.InteropServices;

Console.WriteLine($"System    {RuntimeInformation.OSDescription}");
Console.WriteLine($"Processor {RuntimeInformation.ProcessArchitecture}");
Console.WriteLine($".NET      {RuntimeInformation.FrameworkDescription}");
Console.WriteLine($"Built for {RuntimeInformation.RuntimeIdentifier}");

var memory = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes;
Console.WriteLine($"Memory    {memory / 1024 / 1024} MB");
