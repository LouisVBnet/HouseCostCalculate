Imports System.IO
Imports DataHelper.ConfigurationDataDLL

Public Class LoginLogic

    'Logic
    Public Shared Sub Reload()
        If Not File.Exists(configfilepath) Then
            CreateNewDataFile()
        Else
            GetConfigurationData()
        End If
    End Sub

    Public Shared Function CheckAdmin(InputUsername As String, InputPassword As String) As Boolean
        If (GetUserName = InputUsername) AndAlso (GetPassword = InputPassword) Then
            Return True
        Else
            Return False
        End If
    End Function

End Class
