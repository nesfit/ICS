using System.Diagnostics;

namespace Lecture10.Tests;

/// <summary>Other programs started from C#. The command dotnet is used, because it is on every computer with this course.</summary>
public class Processes(ITestOutputHelper output)
{
    [Fact]
    public async Task Run_and_read_the_output()
    {
        #region run
        var result = await Process.RunAndCaptureTextAsync("dotnet", ["--version"]);

        output.WriteLine($"Exit code: {result.ExitStatus.ExitCode}");
        output.WriteLine($"Output:    {result.StandardOutput}");
        #endregion

        Assert.Equal(0, result.ExitStatus.ExitCode);
        Assert.StartsWith("11.", result.StandardOutput);
    }

    [Fact]
    public async Task Read_the_output_line_by_line()
    {
        var lines = 0;

        #region lines
        using var process = Process.Start(new ProcessStartInfo("dotnet", ["--info"])
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        })!;

        await foreach (var line in process.ReadAllLinesAsync())
        {
            output.WriteLine($"{++lines}: {line.Content}");
        }
        #endregion

        Assert.True(lines > 5);
    }

    [Fact]
    public void The_same_with_events()
    {
        var lines = 0;

        #region events
        using var process = new Process();
        process.StartInfo = new ProcessStartInfo("dotnet", ["--info"])
        {
            RedirectStandardOutput = true,
        };
        process.OutputDataReceived += (_, e) =>
        {
            if (e.Data is not null)
                Interlocked.Increment(ref lines);
        };

        process.Start();
        process.BeginOutputReadLine();
        process.WaitForExit();
        #endregion

        Assert.True(lines > 5);
    }

    [Fact]
    public void Write_to_the_input()
    {
        // A program that reads its input exists on both systems, but it has a different name.
        var (program, arguments) = OperatingSystem.IsWindows()
            ? ("findstr", new[] { "Lemon" })
            : ("grep", ["Lemon"]);

        #region input
        using var process = Process.Start(new ProcessStartInfo(program, arguments)
        {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
        })!;

        process.StandardInput.WriteLine("Lemonade");
        process.StandardInput.WriteLine("Pancakes");
        process.StandardInput.Close();

        var found = process.StandardOutput.ReadToEnd();
        #endregion

        process.WaitForExit();
        Assert.Equal("Lemonade", found.Trim());
    }

    [Fact]
    public async Task Stop_a_program_that_takes_too_long()
    {
        var info = SleepingProgram();

        #region kill
        using var process = Process.Start(info)!;

        if (!process.WaitForExit(TimeSpan.FromMilliseconds(200)))
        {
            process.Kill(entireProcessTree: true);
            await process.WaitForExitAsync();
        }
        #endregion

        Assert.True(process.HasExited);
        Assert.NotEqual(0, process.ExitCode);
    }

    [Fact]
    public async Task Cancellation_stops_the_program_as_well()
    {
        using var limit = new CancellationTokenSource(TimeSpan.FromMilliseconds(200));
        var clock = Stopwatch.StartNew();

        var status = await Process.RunAsync(SleepingProgram(), limit.Token);

        Assert.True(status.Canceled);
        Assert.True(clock.Elapsed < TimeSpan.FromSeconds(20));
    }

    private static ProcessStartInfo SleepingProgram()
        => OperatingSystem.IsWindows()
            ? new ProcessStartInfo("ping", ["-n", "60", "127.0.0.1"])
            : new ProcessStartInfo("sleep", ["60"]);
}
