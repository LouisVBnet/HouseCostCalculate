Imports System.Data
Imports DataHelper.SaveRecordDLL
Imports Data.RecordData


Public Class RecordLogic
    Public Shared Sub InitializeRecordTableLogic()
        'initialize RecordTable, get schema column names from database
        InitializeRecordTable()
    End Sub

    Public Shared Function GetRecordLogic() As DataTable
        GetRecord()
        Return RecordTable
    End Function

    Public Shared Sub SaveRecordLogic(row As DataRow)
        SaveRecord(row)
    End Sub

    Public Shared Sub ChangeRecordLogic(recordtable As DataTable)
        ChangeRecord(recordtable)
    End Sub
End Class