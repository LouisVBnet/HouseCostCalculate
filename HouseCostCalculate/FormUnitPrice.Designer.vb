<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormUnitPrice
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
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormUnitPrice))
        btnCancel = New Button()
        btnConfirm = New Button()
        dgvUnitPrice = New DataGridView()
        PrintPreviewDialog1 = New PrintPreviewDialog()
        CType(dgvUnitPrice, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnCancel
        ' 
        btnCancel.Location = New Point(544, 264)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(75, 23)
        btnCancel.TabIndex = 28
        btnCancel.Text = "取消"
        btnCancel.UseVisualStyleBackColor = True
        ' 
        ' btnConfirm
        ' 
        btnConfirm.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        btnConfirm.Location = New Point(505, 226)
        btnConfirm.Name = "btnConfirm"
        btnConfirm.Size = New Size(147, 23)
        btnConfirm.TabIndex = 27
        btnConfirm.Text = "保存数据"
        btnConfirm.UseVisualStyleBackColor = True
        ' 
        ' dgvUnitPrice
        ' 
        dgvUnitPrice.AllowDrop = True
        dgvUnitPrice.AllowUserToAddRows = False
        dgvUnitPrice.AllowUserToOrderColumns = True
        dgvUnitPrice.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.ColumnHeader
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle1.BackColor = SystemColors.Control
        DataGridViewCellStyle1.Font = New Font("Microsoft YaHei UI", 9F)
        DataGridViewCellStyle1.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        dgvUnitPrice.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvUnitPrice.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvUnitPrice.Dock = DockStyle.Fill
        dgvUnitPrice.EditMode = DataGridViewEditMode.EditOnEnter
        dgvUnitPrice.Location = New Point(0, 0)
        dgvUnitPrice.Name = "dgvUnitPrice"
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvUnitPrice.RowsDefaultCellStyle = DataGridViewCellStyle2
        dgvUnitPrice.Size = New Size(1190, 312)
        dgvUnitPrice.TabIndex = 29
        ' 
        ' PrintPreviewDialog1
        ' 
        PrintPreviewDialog1.AutoScrollMargin = New Size(0, 0)
        PrintPreviewDialog1.AutoScrollMinSize = New Size(0, 0)
        PrintPreviewDialog1.ClientSize = New Size(400, 300)
        PrintPreviewDialog1.Enabled = True
        PrintPreviewDialog1.Icon = CType(resources.GetObject("PrintPreviewDialog1.Icon"), Icon)
        PrintPreviewDialog1.Name = "PrintPreviewDialog1"
        PrintPreviewDialog1.Visible = False
        ' 
        ' FormUnitPrice
        ' 
        AcceptButton = btnConfirm
        AutoScaleDimensions = New SizeF(7F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1190, 312)
        Controls.Add(dgvUnitPrice)
        Controls.Add(btnCancel)
        Controls.Add(btnConfirm)
        Name = "FormUnitPrice"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FormUnitPrice"
        CType(dgvUnitPrice, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnCancel As Button
    Friend WithEvents btnConfirm As Button
    Friend WithEvents dgvUnitPrice As DataGridView
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
End Class
