namespace notePort;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.ToolStrip toolStrip1;
    private System.Windows.Forms.ToolStripButton btnRefresh;
    private System.Windows.Forms.ToolStripButton btnSaveNote;
    private System.Windows.Forms.DataGridView dgvPorts;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPort;
    private System.Windows.Forms.DataGridViewTextBoxColumn colProtocol;
    private System.Windows.Forms.DataGridViewTextBoxColumn colLocalAddress;
    private System.Windows.Forms.DataGridViewTextBoxColumn colProcessId;
    private System.Windows.Forms.DataGridViewTextBoxColumn colProcessName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colProcessPath;
    private System.Windows.Forms.DataGridViewTextBoxColumn colNote;
    private System.Windows.Forms.ContextMenuStrip contextMenuStrip;
    private System.Windows.Forms.ToolStripMenuItem menuCopy;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        toolStrip1 = new System.Windows.Forms.ToolStrip();
        btnRefresh = new System.Windows.Forms.ToolStripButton();
        btnSaveNote = new System.Windows.Forms.ToolStripButton();
        dgvPorts = new System.Windows.Forms.DataGridView();
        colPort = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colProtocol = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colLocalAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colProcessId = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colProcessName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colProcessPath = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
        contextMenuStrip = new System.Windows.Forms.ContextMenuStrip();
        menuCopy = new System.Windows.Forms.ToolStripMenuItem();
        ((System.ComponentModel.ISupportInitialize)dgvPorts).BeginInit();
        contextMenuStrip.SuspendLayout();
        toolStrip1.SuspendLayout();
        SuspendLayout();
        
        toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { btnRefresh, btnSaveNote });
        toolStrip1.Location = new System.Drawing.Point(0, 0);
        toolStrip1.Name = "toolStrip1";
        toolStrip1.Size = new System.Drawing.Size(900, 25);
        toolStrip1.TabIndex = 0;
        toolStrip1.Text = "toolStrip1";
        
        btnRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        btnRefresh.ImageTransparentColor = System.Drawing.Color.Magenta;
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new System.Drawing.Size(36, 22);
        btnRefresh.Text = "刷新";
        btnRefresh.Click += BtnRefresh_Click;
        
        btnSaveNote.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        btnSaveNote.Enabled = false;
        btnSaveNote.ImageTransparentColor = System.Drawing.Color.Magenta;
        btnSaveNote.Name = "btnSaveNote";
        btnSaveNote.Size = new System.Drawing.Size(48, 22);
        btnSaveNote.Text = "保存备注";
        btnSaveNote.Click += BtnSaveNote_Click;
        
        contextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { menuCopy });
        contextMenuStrip.Name = "contextMenuStrip";
        contextMenuStrip.Size = new System.Drawing.Size(100, 26);
        
        menuCopy.Name = "menuCopy";
        menuCopy.Size = new System.Drawing.Size(99, 22);
        menuCopy.Text = "复制";
        menuCopy.Click += MenuCopy_Click;
        
        dgvPorts.AllowUserToAddRows = false;
        dgvPorts.AllowUserToDeleteRows = false;
        dgvPorts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
        | System.Windows.Forms.AnchorStyles.Left) 
        | System.Windows.Forms.AnchorStyles.Right)));
        dgvPorts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        dgvPorts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvPorts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            colPort, colProtocol, colLocalAddress, colProcessId, colProcessName, colProcessPath, colNote });
        dgvPorts.Location = new System.Drawing.Point(0, 28);
        dgvPorts.Name = "dgvPorts";
        dgvPorts.RowHeadersVisible = false;
        dgvPorts.RowHeadersWidth = 51;
        dgvPorts.Size = new System.Drawing.Size(900, 422);
        dgvPorts.TabIndex = 1;
        dgvPorts.ContextMenuStrip = contextMenuStrip;
        dgvPorts.CellBeginEdit += DgvPorts_CellBeginEdit;
        dgvPorts.CellEndEdit += DgvPorts_CellEndEdit;
        
        colPort.DataPropertyName = "Port";
        colPort.HeaderText = "端口号";
        colPort.MinimumWidth = 80;
        colPort.Name = "colPort";
        colPort.ReadOnly = true;
        colPort.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
        colPort.Width = 80;
        
        colProtocol.DataPropertyName = "Protocol";
        colProtocol.HeaderText = "协议";
        colProtocol.MinimumWidth = 60;
        colProtocol.Name = "colProtocol";
        colProtocol.ReadOnly = true;
        colProtocol.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
        colProtocol.Width = 60;
        
        colLocalAddress.DataPropertyName = "LocalAddress";
        colLocalAddress.HeaderText = "本地地址";
        colLocalAddress.MinimumWidth = 100;
        colLocalAddress.Name = "colLocalAddress";
        colLocalAddress.ReadOnly = true;
        colLocalAddress.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
        colLocalAddress.Width = 100;
        
        colProcessId.DataPropertyName = "ProcessId";
        colProcessId.HeaderText = "进程ID";
        colProcessId.MinimumWidth = 80;
        colProcessId.Name = "colProcessId";
        colProcessId.ReadOnly = true;
        colProcessId.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
        colProcessId.Width = 80;
        
        colProcessName.DataPropertyName = "ProcessName";
        colProcessName.HeaderText = "进程名称";
        colProcessName.MinimumWidth = 120;
        colProcessName.Name = "colProcessName";
        colProcessName.ReadOnly = true;
        colProcessName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
        colProcessName.Width = 120;
        
        colProcessPath.DataPropertyName = "ProcessPath";
        colProcessPath.HeaderText = "进程路径";
        colProcessPath.MinimumWidth = 200;
        colProcessPath.Name = "colProcessPath";
        colProcessPath.ReadOnly = true;
        colProcessPath.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
        colProcessPath.Width = 200;
        
        colNote.DataPropertyName = "Note";
        colNote.HeaderText = "备注";
        colNote.MinimumWidth = 150;
        colNote.Name = "colNote";
        colNote.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
        colNote.Width = 150;
        
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(900, 450);
        Controls.Add(dgvPorts);
        Controls.Add(toolStrip1);
        Name = "Form1";
        Text = "端口备注管理";
        Load += Form1_Load;
        ((System.ComponentModel.ISupportInitialize)dgvPorts).EndInit();
        contextMenuStrip.ResumeLayout(false);
        toolStrip1.ResumeLayout(false);
        toolStrip1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
