<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormLogin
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
        Label1 = New Label()
        Label2 = New Label()
        txtUserName = New TextBox()
        txtPassword = New TextBox()
        btnLogin = New Button()
        btnCancel = New Button()
        lblForget = New LinkLabel()
        lblChange = New LinkLabel()
        cboxShowPassword = New CheckBox()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Label1.AutoSize = True
        Label1.Location = New Point(45, 35)
        Label1.Name = "Label1"
        Label1.Size = New Size(44, 17)
        Label1.TabIndex = 10
        Label1.Text = "用户名"
        ' 
        ' Label2
        ' 
        Label2.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Label2.AutoSize = True
        Label2.Location = New Point(45, 76)
        Label2.Name = "Label2"
        Label2.Size = New Size(32, 17)
        Label2.TabIndex = 10
        Label2.Text = "密码"
        ' 
        ' txtUser
        ' 
        txtUserName.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtUserName.Location = New Point(97, 32)
        txtUserName.Name = "txtUser"
        txtUserName.Size = New Size(220, 23)
        txtUserName.TabIndex = 1
        ' 
        ' txtPassword
        ' 
        txtPassword.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtPassword.Location = New Point(97, 73)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "*"c
        txtPassword.Size = New Size(220, 23)
        txtPassword.TabIndex = 2
        ' 
        ' btnLogin
        ' 
        btnLogin.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        btnLogin.Location = New Point(97, 124)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(76, 23)
        btnLogin.TabIndex = 3
        btnLogin.Text = "登录"
        btnLogin.UseVisualStyleBackColor = True
        ' 
        ' btnCancel
        ' 
        btnCancel.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        btnCancel.Location = New Point(241, 124)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(76, 23)
        btnCancel.TabIndex = 5
        btnCancel.Text = "取消Exit"
        btnCancel.UseVisualStyleBackColor = True
        ' 
        ' lblForget
        ' 
        lblForget.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblForget.AutoSize = True
        lblForget.Location = New Point(106, 168)
        lblForget.Name = "lblForget"
        lblForget.Size = New Size(56, 17)
        lblForget.TabIndex = 6
        lblForget.TabStop = True
        lblForget.Text = "忘记密码"
        ' 
        ' lblChange
        ' 
        lblChange.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblChange.AutoSize = True
        lblChange.Location = New Point(251, 168)
        lblChange.Name = "lblChange"
        lblChange.Size = New Size(56, 17)
        lblChange.TabIndex = 7
        lblChange.TabStop = True
        lblChange.Text = "修改密码"
        ' 
        ' cboxShowPassword
        ' 
        cboxShowPassword.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        cboxShowPassword.AutoSize = True
        cboxShowPassword.Location = New Point(322, 76)
        cboxShowPassword.Name = "cboxShowPassword"
        cboxShowPassword.Size = New Size(114, 21)
        cboxShowPassword.TabIndex = 11
        cboxShowPassword.Text = "ShowPassword"
        cboxShowPassword.UseVisualStyleBackColor = True
        ' 
        ' FormLogin
        ' 
        AcceptButton = btnLogin
        AutoScaleDimensions = New SizeF(7F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(435, 212)
        Controls.Add(cboxShowPassword)
        Controls.Add(lblChange)
        Controls.Add(lblForget)
        Controls.Add(btnCancel)
        Controls.Add(btnLogin)
        Controls.Add(txtPassword)
        Controls.Add(txtUserName)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "FormLogin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Login"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtUserName As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents btnCancel As Button
    Friend WithEvents lblForget As LinkLabel
    Friend WithEvents lblChange As LinkLabel
    Friend WithEvents cboxShowPassword As CheckBox
End Class
