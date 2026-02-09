Imports System.Data
Imports Microsoft.Data.SqlClient
Imports Data.ConnectionStringData
Imports Data.RoomUserData

Public Class RoomUserDLL
    Public Shared Sub InitializeRoomUserTable()
        'initialize RoomUserTable, get schema column names from database
        Dim query As String = "SELECT * FROM dbo.RoomUser"
        Try
            RoomUserTable.Clear()
            Using Connection As New SqlConnection(SQLConnectionString)
                Using Adapter As New SqlDataAdapter(query, Connection)
                    Adapter.FillSchema(RoomUserTable, SchemaType.Source)
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Error Loading RoomUser:" & ex.Message, ex)
        End Try
    End Sub

    Public Shared Function GetRoomUser() As System.Data.DataTable
        Dim query As String = "SELECT * FROM dbo.RoomUser"
        Try
            RoomUserTable.Clear()
            Using Connection As New SqlConnection(SQLConnectionString)
                Using Adapter As New SqlDataAdapter(query, Connection)
                    'auto id primary key in fillschema
                    Adapter.FillSchema(RoomUserTable, SchemaType.Source)
                    Adapter.Fill(RoomUserTable)
                End Using
            End Using
            Return RoomUserTable
        Catch ex As Exception
            Throw New Exception("Error Loading RoomUser:" & ex.Message, ex)
        End Try
    End Function

    Public Shared Function SaveRoomUser(row As DataRow) As Boolean
        Try
            Using Connection As New SqlConnection(SQLConnectionString)
                Connection.Open()
                Dim query As String = "INSERT INTO RoomUser (RoomNumber, Name, Gender, PhoneNumber, StartDate) VALUES (@RoomNumber, @Name, @Gender, @PhoneNumber, @StartDate)"
                Using cmd As New SqlCommand(query, Connection)
                    'ID is auto increment in database, no need to add
                    cmd.Parameters.AddWithValue("@RoomNumber", row("RoomNumber"))
                    cmd.Parameters.AddWithValue("@Name", row("Name"))
                    cmd.Parameters.AddWithValue("@Gender", row("Gender"))
                    cmd.Parameters.AddWithValue("@PhoneNumber", row("PhoneNumber"))
                    cmd.Parameters.AddWithValue("@StartDate", row("StartDate"))
                    cmd.ExecuteNonQuery()
                    Return True
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Can not save reocrd to database:" & ex.Message, ex)
            Return False
        End Try
    End Function

    Public Shared Sub ChangeRoomUser()
        Dim query As String = "SELECT * FROM dbo.RoomUser"
        Try
            Using Connection As New SqlConnection(SQLConnectionString)
                Using Adapter As New SqlDataAdapter(query, Connection)
                    Using Builder As New SqlCommandBuilder(Adapter)
                        ' Fill only the schema (columns, PKs, constraints) from the source
                        Adapter.FillSchema(RoomUserTable, SchemaType.Source)
                        Adapter.Update(RoomUserTable)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Can not save changed Reocrd:" & ex.Message, ex)
        End Try
    End Sub
End Class