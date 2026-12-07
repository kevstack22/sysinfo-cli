using SysInfo.CLi.SystemInfo;

namespace SysInfo.CLi.Output;

internal static class ConsoleOutput
{
    public static void Write(SystemInfoSnapshot snapshot)
    {
        TimeSpan uptime = snapshot.SystemUptime;
        string formattedUptime = uptime.Days > 0
            ? $"{uptime.Days} days, {uptime.Hours:D2}:{uptime.Minutes:D2}:{uptime.Seconds:D2}"
            : $"{uptime.Hours:D2}:{uptime.Minutes:D2}:{uptime.Seconds:D2}";

        Console.WriteLine($"Hostname:                {snapshot.Hostname}");
        Console.WriteLine($"Operating system:        {snapshot.OperatingSystem}");
        Console.WriteLine($"System architecture:     {snapshot.SystemArchitecture}");
        Console.WriteLine($"Logical processor count: {snapshot.LogicalProcessorCount}");
        Console.WriteLine($".NET runtime version:    {snapshot.RuntimeVersion}");
        Console.WriteLine($"System uptime:           {formattedUptime}");
    }
}
