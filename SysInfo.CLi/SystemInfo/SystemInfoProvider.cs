using System.Runtime.InteropServices;

namespace SysInfo.CLi.SystemInfo;

internal static class SystemInfoProvider
{
    public static SystemInfoSnapshot GetSnapshot()
    {
        return new SystemInfoSnapshot(
            Environment.MachineName,
            RuntimeInformation.OSDescription,
            RuntimeInformation.OSArchitecture,
            Environment.ProcessorCount,
            Environment.Version,
            TimeSpan.FromMilliseconds(Environment.TickCount64));
    }
}
