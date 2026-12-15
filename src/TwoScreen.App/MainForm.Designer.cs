namespace TwoScreen.App;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        tableLayoutPanel1 = new TableLayoutPanel();
        dataGridView1 = new DataGridView();
        discoveredDeviceBindingSource = new BindingSource(components);
        nameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
        addressDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
        actionDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
        tableLayoutPanel1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)discoveredDeviceBindingSource).BeginInit();
        SuspendLayout();
        // 
        // tableLayoutPanel1
        // 
        tableLayoutPanel1.ColumnCount = 1;
        tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tableLayoutPanel1.Controls.Add(dataGridView1, 0, 0);
        tableLayoutPanel1.Dock = DockStyle.Fill;
        tableLayoutPanel1.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
        tableLayoutPanel1.Location = new Point(0, 0);
        tableLayoutPanel1.Name = "tableLayoutPanel1";
        tableLayoutPanel1.Padding = new Padding(16);
        tableLayoutPanel1.RowCount = 4;
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        tableLayoutPanel1.Size = new Size(800, 450);
        tableLayoutPanel1.TabIndex = 0;
        // 
        // dataGridView1
        // 
        dataGridView1.AutoGenerateColumns = false;
        dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridView1.Columns.AddRange(new DataGridViewColumn[] { nameDataGridViewTextBoxColumn, addressDataGridViewTextBoxColumn, actionDataGridViewTextBoxColumn });
        dataGridView1.DataSource = discoveredDeviceBindingSource;
        dataGridView1.Location = new Point(19, 19);
        dataGridView1.Name = "dataGridView1";
        dataGridView1.Size = new Size(8, 8);
        dataGridView1.TabIndex = 0;
        // 
        // discoveredDeviceBindingSource
        // 
        discoveredDeviceBindingSource.DataSource = typeof(Core.Devices.DiscoveredDevice);
        // 
        // nameDataGridViewTextBoxColumn
        // 
        nameDataGridViewTextBoxColumn.DataPropertyName = "name";
        nameDataGridViewTextBoxColumn.HeaderText = "name";
        nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
        // 
        // addressDataGridViewTextBoxColumn
        // 
        addressDataGridViewTextBoxColumn.DataPropertyName = "Address";
        addressDataGridViewTextBoxColumn.HeaderText = "Address";
        addressDataGridViewTextBoxColumn.Name = "addressDataGridViewTextBoxColumn";
        // 
        // actionDataGridViewTextBoxColumn
        // 
        actionDataGridViewTextBoxColumn.DataPropertyName = "Action";
        actionDataGridViewTextBoxColumn.HeaderText = "Action";
        actionDataGridViewTextBoxColumn.Name = "actionDataGridViewTextBoxColumn";
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(13, 13, 13);
        ClientSize = new Size(800, 450);
        Controls.Add(tableLayoutPanel1);
        Name = "MainForm";
        Text = "2Screen";
        tableLayoutPanel1.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
        ((System.ComponentModel.ISupportInitialize)discoveredDeviceBindingSource).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel tableLayoutPanel1;
    private DataGridView dataGridView1;
    private DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
    private DataGridViewTextBoxColumn addressDataGridViewTextBoxColumn;
    private DataGridViewTextBoxColumn actionDataGridViewTextBoxColumn;
    private BindingSource discoveredDeviceBindingSource;
}
