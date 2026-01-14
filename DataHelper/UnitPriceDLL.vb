
Imports System.Data
Imports System.Data.OleDb
Imports Data.ConnectionStringData
Imports Data.UnitPriceData

Public Class UnitPriceDLL

    Public Shared Query As String = "SELECT * FROM UnitPrice"
    Public Shared UnitPriceTable As New System.Data.DataTable()
    Public Shared Adapter As OleDbDataAdapter
    Public Shared Function GetUnitPrice() As System.Data.DataTable
        Try
            UnitPriceTable.Clear()
            Adapter = New OleDbDataAdapter(Query, ConnectionString)
            Using Builder As New OleDbCommandBuilder(Adapter)
                Adapter.Fill(UnitPriceTable)
                If UnitPriceTable.Columns.Contains("ID") Then
                    UnitPriceTable.PrimaryKey = New DataColumn() {UnitPriceTable.Columns("ID")}
                End If
            End Using
            Return UnitPriceTable
        Catch ex As Exception
            Throw New Exception("Error Loading Unit Price:" & ex.Message, ex)
        End Try
    End Function

    Public Shared Function ChangeUnitPrice() As Integer
        Try
            If Adapter Is Nothing Then
                Throw New InvalidOperationException("Please call GetUnitPrice first and then save the changes")
            End If
            Dim rowAffected As Integer = Adapter.Update(UnitPriceTable)
            If rowAffected > 0 Then
                UnitPriceTable.AcceptChanges()
            End If
            Return rowAffected

        Catch ex As Exception
            Throw New Exception("Can not save changed price:" & ex.Message, ex)
        End Try

    End Function
End Class

