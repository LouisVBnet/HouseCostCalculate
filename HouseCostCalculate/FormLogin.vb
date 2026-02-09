Imports Logic.LoginLogic
Imports Data.LoginData

Public Class FormLogin
    Dim LoginUserName As String
    Dim LoginPassword As String

    'Get Admin data from database when load.
    Private Sub FormLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Login datatable from database 
        GetLoginLogic()
        DataTabletoLogin()
    End Sub

    '  Private Sub FormLogin_Activated(sender As Object, e As EventArgs) Handles Me.Activated
    '     DataTabletoLogin()
    '   End Sub

    'textbox databinding
    Public Sub DataTabletoLogin()
        LoginUserName = LoginTable.Rows(0)("UserName").ToString()
        LoginPassword = LoginTable.Rows(0)("Password").ToString()
        txtUserName.Text = LoginTable.Rows(0)("UserName").ToString()
        txtPassword.Text = LoginTable.Rows(0)("Password").ToString()
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click, btnLogin.Enter
        If (txtUserName.Text = LoginUserName) AndAlso (txtPassword.Text = LoginPassword) Then
            Me.Hide()
            FormCalculate.Show()
        Else
            MessageBox.Show("Wrong username or password")
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Hide()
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