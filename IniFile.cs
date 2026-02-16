namespace notePort;

public class IniFile
{
    private readonly string _filePath;
    private readonly string _section = "PortNotes";

    public IniFile(string filePath)
    {
        _filePath = filePath;
    }

    public string GetNote(int port)
    {
        if (!File.Exists(_filePath))
            return string.Empty;

        var lines = File.ReadAllLines(_filePath);
        var key = $"Port{port}";
        
        foreach (var line in lines)
        {
            var trimmedLine = line.Trim();
            if (trimmedLine.StartsWith($"{key}=", StringComparison.OrdinalIgnoreCase))
            {
                return trimmedLine.Substring(key.Length + 1);
            }
        }
        
        return string.Empty;
    }

    public void SetNote(int port, string note)
    {
        var lines = new List<string>();
        var key = $"Port{port}";
        var found = false;
        var inSection = false;

        if (File.Exists(_filePath))
        {
            lines = File.ReadAllLines(_filePath).ToList();
        }

        for (int i = 0; i < lines.Count; i++)
        {
            var trimmedLine = lines[i].Trim();
            
            if (trimmedLine.StartsWith("[", StringComparison.OrdinalIgnoreCase) && 
                trimmedLine.EndsWith("]", StringComparison.OrdinalIgnoreCase))
            {
                var sectionName = trimmedLine.Substring(1, trimmedLine.Length - 2);
                inSection = string.Equals(sectionName, _section, StringComparison.OrdinalIgnoreCase);
            }
            else if (inSection && trimmedLine.StartsWith($"{key}=", StringComparison.OrdinalIgnoreCase))
            {
                if (string.IsNullOrEmpty(note))
                {
                    lines.RemoveAt(i);
                }
                else
                {
                    lines[i] = $"{key}={note}";
                }
                found = true;
                break;
            }
        }

        if (!found && !string.IsNullOrEmpty(note))
        {
            if (!lines.Any(l => l.Trim().Equals($"[{_section}]", StringComparison.OrdinalIgnoreCase)))
            {
                lines.Add($"[{_section}]");
            }
            lines.Add($"{key}={note}");
        }

        File.WriteAllLines(_filePath, lines);
    }

    public Dictionary<int, string> GetAllNotes()
    {
        var notes = new Dictionary<int, string>();
        
        if (!File.Exists(_filePath))
            return notes;

        var lines = File.ReadAllLines(_filePath);
        var inSection = false;

        foreach (var line in lines)
        {
            var trimmedLine = line.Trim();
            
            if (trimmedLine.StartsWith("[", StringComparison.OrdinalIgnoreCase) && 
                trimmedLine.EndsWith("]", StringComparison.OrdinalIgnoreCase))
            {
                var sectionName = trimmedLine.Substring(1, trimmedLine.Length - 2);
                inSection = string.Equals(sectionName, _section, StringComparison.OrdinalIgnoreCase);
            }
            else if (inSection && trimmedLine.StartsWith("Port", StringComparison.OrdinalIgnoreCase))
            {
                var equalIndex = trimmedLine.IndexOf('=');
                if (equalIndex > 4)
                {
                    var portStr = trimmedLine.Substring(4, equalIndex - 4);
                    if (int.TryParse(portStr, out var port))
                    {
                        var note = trimmedLine.Substring(equalIndex + 1);
                        notes[port] = note;
                    }
                }
            }
        }

        return notes;
    }
}
