Imports Logic.LoginLogic
Imports DataHelper.ConfigurationDataDLL

Public Class FormLogin

    'Get configuration data from txt file when load. If the configuration file doesn't exist, then create a new one.
    'UI
    Public Sub FormLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Reload()
        txtUser.Text = GetUserName
        txtPassword.Text = GetPassword
    End Sub
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click, btnLogin.Enter
        If CheckAdmin(txtUser.Text, txtPassword.Text) = True Then
            Me.Hide()
            FormCalculate.Show()
        Else
            MessageBox.Show("Wrong username or password")
        End If
    End Sub


    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub

    Private Sub lblForget_Click(sender As Object, e As EventArgs) Handles lblForget.Click
        Me.Hide()
        FormPassword.Show()
        FormPassword.boxSelect.SelectedIndex = 0
    End Sub

    Private Sub lblChange_Click(sender As Object, e As EventArgs) Handles lblChange.Click
            Me.Hide()
            FormPassword.Show()
            FormPassword.boxSelect.SelectedIndex = 1
        End Sub

    Private Sub cboxShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles cboxShowPassword.CheckedChanged
        If cboxShowPassword.Checked Then
            txtPassword.PasswordChar = ""
        Else
            txtPassword.PasswordChar = "*"
        End If
    End Sub




End Class

