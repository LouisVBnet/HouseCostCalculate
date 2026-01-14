<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormInformation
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
        txtInformation = New TextBox()
        SuspendLayout()
        ' 
        ' txtInformation
        ' 
        txtInformation.Location = New Point(12, 12)
        txtInformation.Multiline = True
        txtInformation.Name = "txtInformation"
        txtInformation.Size = New Size(610, 426)
        txtInformation.TabIndex = 0
        ' 
        ' FormInformation
        ' 
        AutoScaleDimensions = New SizeF(7F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(634, 450)
        Controls.Add(txtInformation)
        Name = "FormInformation"
        Text = "Information"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtInformation As TextBox
End Class
