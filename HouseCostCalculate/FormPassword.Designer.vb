<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormPassword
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
        txtPhoneNumber = New TextBox()
        Label1 = New Label()
        boxSelect = New ComboBox()
        txtUser = New TextBox()
        Label2 = New Label()
        txtOldPassword = New TextBox()
        Label3 = New Label()
        txtNewPassword = New TextBox()
        Label4 = New Label()
        txtSurePassword = New TextBox()
        Label5 = New Label()
        btnConfirm = New Button()
        btnCancel = New Button()
        SuspendLayout()
        ' 
        ' txtPhoneNumber
        ' 
        txtPhoneNumber.Location = New Point(114, 66)
        txtPhoneNumber.Name = "txtPhoneNumber"
        txtPhoneNumber.Size = New Size(219, 23)
        txtPhoneNumber.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(27, 69)
        Label1.Name = "Label1"
        Label1.Size = New Size(44, 17)
        Label1.TabIndex = 3
        Label1.Text = "手机号"
        ' 
        ' boxSelect
        ' 
        boxSelect.FormattingEnabled = True
        boxSelect.Items.AddRange(New Object() {"忘记密码", "修改密码"})
        boxSelect.Location = New Point(27, 12)
        boxSelect.Name = "boxSelect"
        boxSelect.Size = New Size(306, 25)
        boxSelect.TabIndex = 0
        ' 
        ' txtUser
        ' 
        txtUser.Location = New Point(114, 109)
        txtUser.Name = "txtUser"
        txtUser.Size = New Size(219, 23)
        txtUser.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(27, 112)
        Label2.Name = "Label2"
        Label2.Size = New Size(44, 17)
        Label2.TabIndex = 6
        Label2.Text = "用户名"
        ' 
        ' txtOldPassword
        ' 
        txtOldPassword.Location = New Point(114, 150)
        txtOldPassword.Name = "txtOldPassword"
        txtOldPassword.Size = New Size(219, 23)
        txtOldPassword.TabIndex = 3
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(27, 153)
        Label3.Name = "Label3"
        Label3.Size = New Size(44, 17)
        Label3.TabIndex = 8
        Label3.Text = "原密码"
        ' 
        ' txtNewPassword
        ' 
        txtNewPassword.Location = New Point(114, 192)
        txtNewPassword.Name = "txtNewPassword"
        txtNewPassword.Size = New Size(219, 23)
        txtNewPassword.TabIndex = 4
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(27, 195)
        Label4.Name = "Label4"
        Label4.Size = New Size(44, 17)
        Label4.TabIndex = 10
        Label4.Text = "新密码"
        ' 
        ' txtSurePassword
        ' 
        txtSurePassword.Location = New Point(114, 239)
        txtSurePassword.Name = "txtSurePassword"
        txtSurePassword.Size = New Size(219, 23)
        txtSurePassword.TabIndex = 5
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(27, 242)
        Label5.Name = "Label5"
        Label5.Size = New Size(68, 17)
        Label5.TabIndex = 12
        Label5.Text = "确认新密码"
        ' 
        ' btnConfirm
        ' 
        btnConfirm.Location = New Point(114, 286)
        btnConfirm.Name = "btnConfirm"
        btnConfirm.Size = New Size(75, 23)
        btnConfirm.TabIndex = 14
        btnConfirm.Text = "确定"
        btnConfirm.UseVisualStyleBackColor = True
        ' 
        ' btnCancel
        ' 
        btnCancel.Location = New Point(258, 286)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(75, 23)
        btnCancel.TabIndex = 15
        btnCancel.Text = "取消"
        btnCancel.UseVisualStyleBackColor = True
        ' 
        ' FormPassword
        ' 
        AcceptButton = btnConfirm
        AutoScaleDimensions = New SizeF(7F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(374, 336)
        Controls.Add(btnCancel)
        Controls.Add(btnConfirm)
        Controls.Add(txtSurePassword)
        Controls.Add(Label5)
        Controls.Add(txtNewPassword)
        Controls.Add(Label4)
        Controls.Add(txtOldPassword)
        Controls.Add(Label3)
        Controls.Add(txtUser)
        Controls.Add(Label2)
        Controls.Add(boxSelect)
        Controls.Add(txtPhoneNumber)
        Controls.Add(Label1)
        Name = "FormPassword"
        Text = "FormPassword"
        WindowState = FormWindowState.Maximized
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtPhoneNumber As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents boxSelect As ComboBox
    Friend WithEvents txtUser As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtOldPassword As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtNewPassword As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtSurePassword As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents btnConfirm As Button
    Friend WithEvents btnCancel As Button
End Class
