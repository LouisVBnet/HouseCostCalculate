Imports System.IO
Imports Data.FilePathData

Public Class DataBaseDLL
    Sub CreateDatabase()
        If Not File.Exists(DataBaseFilePath) Then
            Directory.CreateDirectory(DataBaseFilePath)
        End If
    End Sub

End Class

