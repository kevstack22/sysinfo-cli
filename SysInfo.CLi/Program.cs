using SysInfo.CLi.Output;
using SysInfo.CLi.SystemInfo;

namespace SysInfo.CLi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SystemInfoSnapshot snapshot = SystemInfoProvider.GetSnapshot();
            ConsoleOutput.Write(snapshot);
        }
    }
}
