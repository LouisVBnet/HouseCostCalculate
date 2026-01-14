Imports Logic.LoginLogic
Imports Data.LoginData
Public Class FormPassword
    Dim PhoneNumber As Integer
    Dim LoginUserName As String
    Dim LoginPassword As String
    Private Sub FormPassword_Load(sender As Object, e As EventArgs) Handles Me.Load
        'two direction databinding
        'id column is readonly  
        dgvPassword.DataSource = LoginTable
        If dgvPassword.Rows.Count > 0 Then
            dgvPassword.Columns(0).ReadOnly = True
        End If

        LoginPassword = LoginTable.Rows(0)("Password").ToString()

        txtPhoneNumber.DataBindings.Add("Text", LoginTable.DefaultView, "PhoneNumber", True, DataSourceUpdateMode.OnPropertyChanged)
        txtUserName.DataBindings.Add("Text", LoginTable.DefaultView, "UserName", True, DataSourceUpdateMode.OnPropertyChanged)
        txtNewPassword.DataBindings.Add("Text", LoginTable.DefaultView, "Password", True, DataSourceUpdateMode.OnPropertyChanged)
    End Sub

    Public Sub boxSelect_SelectedIndexChanged(sender As Object, e As EventArgs) Handles boxSelect.SelectedIndexChanged
        Select Case boxSelect.SelectedIndex
            Case 0
                txtPhoneNumber.Enabled = True
                txtUserName.Enabled = True
                txtPassword.Enabled = False
                txtNewPassword.Enabled = True
                txtSurePassword.Enabled = True
            Case 1
                txtPhoneNumber.Enabled = True
                txtUserName.Enabled = True
                txtPassword.Enabled = True
                txtNewPassword.Enabled = True
                txtSurePassword.Enabled = True
        End Select
    End Sub

    'LOGIC
    'Change new password and save it to database. If wrong,show message.
    Private Sub btnConfirm_Click(sender As Object, e As EventArgs) Handles btnConfirm.Click
        If LoginPassword = txtPassword.Text Then
            If txtNewPassword.Text = txtSurePassword.Text Then
                Try
                    ChangeLoginLogic()
                    MessageBox.Show("you have changed the password.")
                    Me.Hide()
                    'changed data to login form
                    FormLogin.DataTabletoLogin()
                    FormLogin.Show()
                Catch ex As Exception
                    MessageBox.Show("Can not sava data to the file" & ex.Message)
                End Try
            Else
                MessageBox.Show("The new password should be the same as the confirmed password.")
            End If
        Else
            MessageBox.Show("The old password is wrong.")
        End If
    End Sub
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Hide()
        FormLogin.Show()
    End Sub
End Class