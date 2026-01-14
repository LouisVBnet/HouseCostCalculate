Imports System.Data
Imports Microsoft.Data.SqlClient
Imports Data.ConnectionStringData
Imports Data.UnitPriceData

Public Class UnitPriceDLL
    Private Shared Query As String = "SELECT * FROM dbo.UnitPrice WHERE ID=1"
    Public Shared Function GetUnitPrice() As System.Data.DataTable
        Try
            UnitPriceTable.Clear()
            Using Connection As New SqlConnection(SQLConnectionString)
                Using Adapter As New SqlDataAdapter(Query, Connection)
                    'auto id=1 primary key in fillschema
                    Adapter.FillSchema(UnitPriceTable, SchemaType.Source)
                    Adapter.Fill(UnitPriceTable)
                End Using
            End Using
            Return UnitPriceTable
        Catch ex As Exception
            Throw New Exception("Error Loading Unit Price:" & ex.Message, ex)
        End Try
    End Function

    Public Shared Sub ChangeUnitPrice()
        Try
            Using Connection As New SqlConnection(SQLConnectionString)
                Using Adapter As New SqlDataAdapter(Query, Connection)
                    Using Builder As New SqlCommandBuilder(Adapter)
                        ' Fill only the schema (columns, PKs, constraints) from the source
                        Adapter.FillSchema(UnitPriceTable, SchemaType.Source)
                        Adapter.Update(UnitPriceTable)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Can not save changed price:" & ex.Message, ex)
        End Try

    End Sub
End Class

