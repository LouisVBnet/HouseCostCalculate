<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormRecordSubmit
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
        dgvSubmitRecord = New DataGridView()
        CType(dgvSubmitRecord, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgvSubmitRecord
        ' 
        dgvSubmitRecord.AllowUserToAddRows = False
        dgvSubmitRecord.AllowUserToDeleteRows = False
        dgvSubmitRecord.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvSubmitRecord.Dock = DockStyle.Fill
        dgvSubmitRecord.Location = New Point(0, 0)
        dgvSubmitRecord.Name = "dgvSubmitRecord"
        dgvSubmitRecord.ReadOnly = True
        dgvSubmitRecord.Size = New Size(1290, 664)
        dgvSubmitRecord.TabIndex = 0
        ' 
        ' FormRecordSubmit
        ' 
        AutoScaleDimensions = New SizeF(7F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1290, 664)
        Controls.Add(dgvSubmitRecord)
        Name = "FormRecordSubmit"
        Text = "Form Rocord Submit"
        CType(dgvSubmitRecord, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents dgvSubmitRecord As DataGridView
End Class
