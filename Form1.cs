using System.Data;

namespace notePort;

public partial class Form1 : Form
{
    private readonly PortService _portService;
    private readonly IniFile _iniFile;
    private SortableBindingList<PortInfo> _portInfos = new();
    private Dictionary<int, string> _notes = new();
    private bool _hasChanges;
    private string _oldNoteValue = string.Empty;

    public Form1()
    {
        InitializeComponent();
        _portService = new PortService();
        var userPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        _iniFile = new IniFile(Path.Combine(userPath, ".noteport.ini"));
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        LoadData();
    }

    private void LoadData()
    {
        _notes = _iniFile.GetAllNotes();
        var ports = _portService.GetListeningPorts();

        foreach (var portInfo in ports)
        {
            if (_notes.TryGetValue(portInfo.Port, out var note))
            {
                portInfo.Note = note;
            }
        }

        _portInfos = new SortableBindingList<PortInfo>(ports);
        dgvPorts.DataSource = _portInfos;
        _hasChanges = false;
        UpdateSaveButtonState();
    }

    private void BtnRefresh_Click(object? sender, EventArgs e)
    {
        if (_hasChanges)
        {
            var result = MessageBox.Show(
                "有未保存的备注，是否保存？",
                "确认",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                SaveAllNotes();
            }
            else if (result == DialogResult.Cancel)
            {
                return;
            }
        }

        LoadData();
    }

    private void BtnSaveNote_Click(object? sender, EventArgs e)
    {
        SaveAllNotes();
    }

    private void DgvPorts_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.ColumnIndex == dgvPorts.Columns["colNote"]!.Index && e.RowIndex >= 0)
        {
            var newNote = dgvPorts.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString() ?? string.Empty;
            
            if (_oldNoteValue != newNote)
            {
                var portInfo = _portInfos[e.RowIndex];
                portInfo.Note = newNote;
                _hasChanges = true;
                UpdateSaveButtonState();
            }
        }
    }

    private void DgvPorts_CellBeginEdit(object? sender, DataGridViewCellCancelEventArgs e)
    {
        if (e.ColumnIndex == dgvPorts.Columns["colNote"]!.Index && e.RowIndex >= 0)
        {
            _oldNoteValue = dgvPorts.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString() ?? string.Empty;
        }
    }

    private void SaveAllNotes()
    {
        try
        {
            foreach (var portInfo in _portInfos.ToList())
            {
                if (!string.IsNullOrEmpty(portInfo.Note))
                {
                    _iniFile.SetNote(portInfo.Port, portInfo.Note);
                }
                else if (_notes.ContainsKey(portInfo.Port))
                {
                    _iniFile.SetNote(portInfo.Port, string.Empty);
                }
            }

            _notes = _iniFile.GetAllNotes();
            _hasChanges = false;
            UpdateSaveButtonState();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"保存失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void UpdateSaveButtonState()
    {
        btnSaveNote.Enabled = _hasChanges;
    }

    private void MenuCopy_Click(object? sender, EventArgs e)
    {
        if (dgvPorts.CurrentCell != null && dgvPorts.CurrentCell.Value != null)
        {
            Clipboard.SetText(dgvPorts.CurrentCell.Value.ToString() ?? string.Empty);
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (_hasChanges)
        {
            var result = MessageBox.Show(
                "有未保存的备注，是否保存？",
                "确认",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                SaveAllNotes();
            }
            else if (result == DialogResult.Cancel)
            {
                e.Cancel = true;
                return;
            }
        }

        base.OnFormClosing(e);
    }
}
