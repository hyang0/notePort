using System.Diagnostics;

namespace notePort;

public class PortService
{
    public List<PortInfo> GetListeningPorts()
    {
        var portInfos = new List<PortInfo>();
        var processCache = new Dictionary<int, (string Name, string Path)>();

        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "netstat.exe",
                Arguments = "-ano",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = new Process { StartInfo = startInfo };
            process.Start();

            var output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();

            var lines = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var line in lines)
            {
                var trimmedLine = line.Trim();
                
                if (!trimmedLine.StartsWith("TCP"))
                    continue;

                var parts = trimmedLine.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 5)
                    continue;

                var state = parts[3];
                if (state != "LISTENING")
                    continue;

                var localAddress = parts[1];
                var portIndex = localAddress.LastIndexOf(':');
                if (portIndex < 0)
                    continue;

                var address = localAddress.Substring(0, portIndex);
                var portStr = localAddress.Substring(portIndex + 1);

                if (!int.TryParse(portStr, out var port))
                    continue;

                var pidStr = parts[4];
                if (!int.TryParse(pidStr, out var pid))
                    continue;

                if (!processCache.TryGetValue(pid, out var processInfo))
                {
                    processInfo = GetProcessInfo(pid);
                    processCache[pid] = processInfo;
                }

                portInfos.Add(new PortInfo
                {
                    Port = port,
                    Protocol = "TCP",
                    LocalAddress = address,
                    ProcessId = pid,
                    ProcessName = processInfo.Name,
                    ProcessPath = processInfo.Path
                });
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error getting ports: {ex.Message}");
        }

        return portInfos.DistinctBy(p => p.Port).OrderBy(p => p.Port).ToList();
    }

    private (string Name, string Path) GetProcessInfo(int pid)
    {
        try
        {
            var process = Process.GetProcessById(pid);
            var name = process.ProcessName;
            var path = string.Empty;

            try
            {
                path = process.MainModule?.FileName ?? string.Empty;
            }
            catch
            {
                path = "N/A (Access Denied)";
            }

            return (name, path);
        }
        catch
        {
            return ("N/A", "N/A");
        }
    }
}
