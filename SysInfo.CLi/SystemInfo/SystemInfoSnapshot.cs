using System.Runtime.InteropServices;

namespace SysInfo.CLi.SystemInfo;

internal sealed record SystemInfoSnapshot(
    string Hostname,
    string OperatingSystem,
    Architecture SystemArchitecture,
    int LogicalProcessorCount,
    Version RuntimeVersion,
    TimeSpan SystemUptime);
