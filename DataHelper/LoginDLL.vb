Imports System.Data
Imports Data.ConnectionStringData
Imports Data.LoginData
Imports Microsoft.Data.SqlClient


Public Class LoginDLL

    Shared Query As String = "SELECT * FROM dbo.Login WHERE ID=1"
    Public Shared Function GetLogin() As DataTable
        Try
            LoginTable.Clear()
            Using Connection As New SqlConnection(SQLConnectionString)
                Using Adapter As New SqlDataAdapter(Query, Connection)
                    'auto id primary key
                    Adapter.FillSchema(LoginTable, SchemaType.Source)
                    Adapter.Fill(LoginTable)
                End Using
            End Using
            Return LoginTable
        Catch ex As Exception
            Throw New Exception("Error Loading account and password:" & ex.Message, ex)
        End Try
    End Function

    Public Shared Sub ChangeLogin()
        Try
            Using Connection As New SqlConnection(SQLConnectionString)
                Using Adapter As New SqlDataAdapter(Query, Connection)
                    Using Builder As New SqlCommandBuilder(Adapter)
                        ' Set the quote characters for SQL identifiers
                        ' Builder.QuotePrefix = "["
                        ' Builder.QuoteSuffix = "]"
                        ' Fill only the schema (columns, PKs, constraints) from the source
                        Adapter.FillSchema(LoginTable, SchemaType.Source)
                        Adapter.Update(LoginTable)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Can not save changed password:" & ex.Message, ex)
        End Try
    End Sub
End Class