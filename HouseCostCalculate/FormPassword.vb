Imports Logic.ChangePasswordLogic
Imports Logic.LoginLogic
Imports DataHelper.ConfigurationDataDLL

Public Class FormPassword
    'UI
    Public Sub boxSelect_SelectedIndexChanged(sender As Object, e As EventArgs) Handles boxSelect.SelectedIndexChanged
        Select Case boxSelect.SelectedIndex
            Case 0
                txtPhoneNumber.Enabled = True
                txtUser.Enabled = True
                txtOldPassword.Enabled = False
                txtNewPassword.Enabled = True
                txtSurePassword.Enabled = True
            Case 1
                txtPhoneNumber.Enabled = True
                txtUser.Enabled = True
                txtOldPassword.Enabled = True
                txtNewPassword.Enabled = True
                txtSurePassword.Enabled = True
        End Select
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Hide()
        FormLogin.Show()
    End Sub



    'LOGIC
    'Change new password and save it to relevant section in txt file. If wrong,show message.
    Public Sub btnConfirm_Click(sender As Object, e As EventArgs) Handles btnConfirm.Click
        If GetPassword = txtOldPassword.Text Then
            If txtNewPassword.Text = txtSurePassword.Text Then
                Try
                    ChangePassword(txtPhoneNumber.Text, txtUser.Text, txtNewPassword.Text)
                    MessageBox.Show("you have changed the password.")
                    Me.Hide()
                    Reload()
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



End Class