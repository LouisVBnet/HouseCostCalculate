<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormRecord
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As DataGridViewCellStyle = New DataGridViewCellStyle()
        TXTEndDate = New DateTimePicker()
        TXTStartDate = New DateTimePicker()
        TXTRoomNumber = New ComboBox()
        TextBox4 = New TextBox()
        ButtonQuery = New Button()
        dgvRecord = New DataGridView()
        RecordDataBindingSource = New BindingSource(components)
        MenuStrip1 = New MenuStrip()
        FileToolStripMenuItem = New ToolStripMenuItem()
        SaveChangeToolStripMenuItem = New ToolStripMenuItem()
        ExportReordToolStripMenuItem = New ToolStripMenuItem()
        ExitToolStripMenuItem = New ToolStripMenuItem()
        EditToolStripMenuItem = New ToolStripMenuItem()
        AddRowToolStripMenuItem = New ToolStripMenuItem()
        DeleteRowToolStripMenuItem = New ToolStripMenuItem()
        PreviousPageToolStripMenuItem = New ToolStripMenuItem()
        NextToolStripMenuItem = New ToolStripMenuItem()
        ViewChartToolStripMenuItem = New ToolStripMenuItem()
        CType(dgvRecord, ComponentModel.ISupportInitialize).BeginInit()
        CType(RecordDataBindingSource, ComponentModel.ISupportInitialize).BeginInit()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' TXTEndDate
        ' 
        TXTEndDate.Location = New Point(291, 35)
        TXTEndDate.Name = "TXTEndDate"
        TXTEndDate.Size = New Size(134, 23)
        TXTEndDate.TabIndex = 6
        TXTEndDate.Value = New Date(2023, 9, 3, 0, 0, 0, 0)
        ' 
        ' TXTStartDate
        ' 
        TXTStartDate.Location = New Point(147, 36)
        TXTStartDate.Name = "TXTStartDate"
        TXTStartDate.Size = New Size(120, 23)
        TXTStartDate.TabIndex = 5
        TXTStartDate.Value = New Date(2023, 9, 3, 0, 0, 0, 0)
        ' 
        ' TXTRoomNumber
        ' 
        TXTRoomNumber.FormattingEnabled = True
        TXTRoomNumber.Items.AddRange(New Object() {"101RoomEast", "102RoomSouth", "103RoomWest"})
        TXTRoomNumber.Location = New Point(21, 35)
        TXTRoomNumber.Name = "TXTRoomNumber"
        TXTRoomNumber.Size = New Size(120, 25)
        TXTRoomNumber.TabIndex = 4
        TXTRoomNumber.Text = "101RoomRast"
        ' 
        ' TextBox4
        ' 
        TextBox4.Enabled = False
        TextBox4.Location = New Point(271, 35)
        TextBox4.Name = "TextBox4"
        TextBox4.Size = New Size(17, 23)
        TextBox4.TabIndex = 7
        TextBox4.Text = "-"
        TextBox4.TextAlign = HorizontalAlignment.Center
        ' 
        ' ButtonQuery
        ' 
        ButtonQuery.Location = New Point(431, 35)
        ButtonQuery.Name = "ButtonQuery"
        ButtonQuery.Size = New Size(75, 23)
        ButtonQuery.TabIndex = 8
        ButtonQuery.Text = "查询"
        ButtonQuery.UseVisualStyleBackColor = True
        ' 
        ' dgvRecord
        ' 
        dgvRecord.AllowDrop = True
        dgvRecord.AllowUserToAddRows = False
        dgvRecord.AllowUserToDeleteRows = False
        dgvRecord.AllowUserToOrderColumns = True
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvRecord.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        dgvRecord.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        dgvRecord.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle2.BackColor = SystemColors.Control
        DataGridViewCellStyle2.Font = New Font("Microsoft YaHei UI", 9F)
        DataGridViewCellStyle2.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.True
        dgvRecord.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        dgvRecord.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle3.BackColor = SystemColors.Window
        DataGridViewCellStyle3.Font = New Font("Microsoft YaHei UI", 9F)
        DataGridViewCellStyle3.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.False
        dgvRecord.DefaultCellStyle = DataGridViewCellStyle3
        dgvRecord.Dock = DockStyle.Bottom
        dgvRecord.Location = New Point(0, 60)
        dgvRecord.Name = "dgvRecord"
        DataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle4.BackColor = SystemColors.Control
        DataGridViewCellStyle4.Font = New Font("Microsoft YaHei UI", 9F)
        DataGridViewCellStyle4.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = DataGridViewTriState.True
        dgvRecord.RowHeadersDefaultCellStyle = DataGridViewCellStyle4
        dgvRecord.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders
        DataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvRecord.RowsDefaultCellStyle = DataGridViewCellStyle5
        dgvRecord.Size = New Size(1158, 600)
        dgvRecord.TabIndex = 9
        ' 
        ' RecordDataBindingSource
        ' 
        RecordDataBindingSource.DataSource = GetType(Data.RecordData)
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.Items.AddRange(New ToolStripItem() {FileToolStripMenuItem, EditToolStripMenuItem, AddRowToolStripMenuItem, DeleteRowToolStripMenuItem, PreviousPageToolStripMenuItem, NextToolStripMenuItem, ViewChartToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1158, 25)
        MenuStrip1.TabIndex = 10
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' FileToolStripMenuItem
        ' 
        FileToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {SaveChangeToolStripMenuItem, ExportReordToolStripMenuItem, ExitToolStripMenuItem})
        FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        FileToolStripMenuItem.Size = New Size(39, 21)
        FileToolStripMenuItem.Text = "File"
        ' 
        ' SaveChangeToolStripMenuItem
        ' 
        SaveChangeToolStripMenuItem.Name = "SaveChangeToolStripMenuItem"
        SaveChangeToolStripMenuItem.Size = New Size(157, 22)
        SaveChangeToolStripMenuItem.Text = "Save Change"
        ' 
        ' ExportReordToolStripMenuItem
        ' 
        ExportReordToolStripMenuItem.Name = "ExportReordToolStripMenuItem"
        ExportReordToolStripMenuItem.Size = New Size(157, 22)
        ExportReordToolStripMenuItem.Text = "Export record"
        ' 
        ' ExitToolStripMenuItem
        ' 
        ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        ExitToolStripMenuItem.Size = New Size(157, 22)
        ExitToolStripMenuItem.Text = "Exit"
        ' 
        ' EditToolStripMenuItem
        ' 
        EditToolStripMenuItem.Name = "EditToolStripMenuItem"
        EditToolStripMenuItem.Size = New Size(88, 21)
        EditToolStripMenuItem.Text = "Edit Record"
        ' 
        ' AddRowToolStripMenuItem
        ' 
        AddRowToolStripMenuItem.Name = "AddRowToolStripMenuItem"
        AddRowToolStripMenuItem.Size = New Size(73, 21)
        AddRowToolStripMenuItem.Text = "Add Row"
        ' 
        ' DeleteRowToolStripMenuItem
        ' 
        DeleteRowToolStripMenuItem.Name = "DeleteRowToolStripMenuItem"
        DeleteRowToolStripMenuItem.Size = New Size(86, 21)
        DeleteRowToolStripMenuItem.Text = "Delete Row"
        ' 
        ' PreviousPageToolStripMenuItem
        ' 
        PreviousPageToolStripMenuItem.Name = "PreviousPageToolStripMenuItem"
        PreviousPageToolStripMenuItem.Size = New Size(102, 21)
        PreviousPageToolStripMenuItem.Text = "Previous Page"
        ' 
        ' NextToolStripMenuItem
        ' 
        NextToolStripMenuItem.Name = "NextToolStripMenuItem"
        NextToolStripMenuItem.Size = New Size(80, 21)
        NextToolStripMenuItem.Text = "Next Page"
        ' 
        ' ViewChartToolStripMenuItem
        ' 
        ViewChartToolStripMenuItem.Name = "ViewChartToolStripMenuItem"
        ViewChartToolStripMenuItem.Size = New Size(82, 21)
        ViewChartToolStripMenuItem.Text = "View Chart"
        ' 
        ' FormRecord
        ' 
        AutoScaleDimensions = New SizeF(7F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        AutoScroll = True
        ClientSize = New Size(1175, 625)
        Controls.Add(dgvRecord)
        Controls.Add(ButtonQuery)
        Controls.Add(TextBox4)
        Controls.Add(TXTEndDate)
        Controls.Add(TXTStartDate)
        Controls.Add(TXTRoomNumber)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "FormRecord"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FormRecord"
        WindowState = FormWindowState.Maximized
        CType(dgvRecord, ComponentModel.ISupportInitialize).EndInit()
        CType(RecordDataBindingSource, ComponentModel.ISupportInitialize).EndInit()
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents TXTEndDate As DateTimePicker
    Friend WithEvents TXTStartDate As DateTimePicker
    Friend WithEvents TXTRoomNumber As ComboBox
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents ButtonQuery As Button
    Friend WithEvents dgvRecord As DataGridView
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EditToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SaveChangeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExportReordToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AddRowToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DeleteRowToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PreviousPageToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents NextToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RecordDataBindingSource As BindingSource
    Friend WithEvents ViewChartToolStripMenuItem As ToolStripMenuItem
End Class
