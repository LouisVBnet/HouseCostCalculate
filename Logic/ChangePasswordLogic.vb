Imports DataHelper.ConfigurationDataDLL

Public Class ChangePasswordLogic

    'Logic
    Public Shared Sub ChangePassword(NewPhoneNumber As String, NewUserName As String, NewPassword As String)
        SaveAdminData(NewPhoneNumber, NewUserName, NewPassword)
    End Sub
End Class