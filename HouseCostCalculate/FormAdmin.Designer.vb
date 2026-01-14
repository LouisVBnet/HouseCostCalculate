<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormAdmin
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
        DataGridView1 = New DataGridView()
        房间号 = New DataGridViewTextBoxColumn()
        LiveDate = New DataGridViewTextBoxColumn()
        Column3 = New DataGridViewTextBoxColumn()
        Column4 = New DataGridViewTextBoxColumn()
        Column5 = New DataGridViewTextBoxColumn()
        ButtonSave = New Button()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToOrderColumns = True
        DataGridView1.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {房间号, LiveDate, Column3, Column4, Column5})
        DataGridView1.Location = New Point(1, 12)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.Size = New Size(787, 380)
        DataGridView1.TabIndex = 10
        ' 
        ' 房间号
        ' 
        房间号.HeaderText = "房间号"
        房间号.Name = "房间号"
        ' 
        ' LiveDate
        ' 
        LiveDate.HeaderText = "入住日期"
        LiveDate.Name = "LiveDate"
        ' 
        ' Column3
        ' 
        Column3.HeaderText = "房租"
        Column3.Name = "Column3"
        ' 
        ' Column4
        ' 
        Column4.HeaderText = "联系人"
        Column4.Name = "Column4"
        ' 
        ' Column5
        ' 
        Column5.HeaderText = "联系方式"
        Column5.Name = "Column5"
        ' 
        ' ButtonSave
        ' 
        ButtonSave.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        ButtonSave.Location = New Point(12, 415)
        ButtonSave.Name = "ButtonSave"
        ButtonSave.Size = New Size(75, 23)
        ButtonSave.TabIndex = 11
        ButtonSave.Text = "保存数据"
        ButtonSave.UseVisualStyleBackColor = True
        ' 
        ' FormAdmin
        ' 
        AutoScaleDimensions = New SizeF(7F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(ButtonSave)
        Controls.Add(DataGridView1)
        Name = "FormAdmin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FormAdmin"
        WindowState = FormWindowState.Maximized
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents ButtonSave As Button
    Friend WithEvents 房间号 As DataGridViewTextBoxColumn
    Friend WithEvents LiveDate As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
End Class
