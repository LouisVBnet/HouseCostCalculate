Imports System.Data
Imports DataHelper.LoginDLL

Public Class LoginLogic
    'Logic
    Public Shared Function GetLoginLogic() As DataTable
        Return GetLogin()
    End Function
    Public Shared Sub ChangeLoginLogic()
        ChangeLogin()
    End Sub
End Class
