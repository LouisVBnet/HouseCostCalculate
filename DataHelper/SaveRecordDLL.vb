Imports System.Data
Imports Microsoft.Data.SqlClient
Imports Data.ConnectionStringData
Imports Data.RecordData

Public Class SaveRecordDLL
    Public Shared Sub InitializeRecordTable()
        'initialize RecordTable, get schema column names from database, get last ID
        Dim query As String = "SELECT * FROM dbo.Record; SELECT SCOPE_IDENTITY();"
        Try
            RecordTable.Clear()
            RecordTableSubmit.Clear()
            Using Connection As New SqlConnection(SQLConnectionString)
                Connection.Open()
                Using Command As New SqlCommand(query, Connection)
                    Using Adapter As New SqlDataAdapter(query, Connection)
                        Adapter.FillSchema(RecordTable, SchemaType.Source)
                        Adapter.FillSchema(RecordTableSubmit, SchemaType.Source)
                        Dim result As Object = Command.ExecuteScalar()
                        If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                            LastID = Convert.ToInt32(result)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Error Loading Record:" & ex.Message, ex)
        End Try
    End Sub

    Public Shared Function GetRecord() As System.Data.DataTable
        Dim query As String = "SELECT * FROM dbo.Record"
        Try
            RecordTable.Clear()
            Using Connection As New SqlConnection(SQLConnectionString)
                Using Adapter As New SqlDataAdapter(query, Connection)
                    'auto id primary key in fillschema
                    Adapter.FillSchema(RecordTable, SchemaType.Source)
                    Adapter.Fill(RecordTable)
                End Using
            End Using
            Return RecordTable
        Catch ex As Exception
            Throw New Exception("Error Loading Record:" & ex.Message, ex)
        End Try
    End Function

    Public Shared Function SaveRecord(row As DataRow) As Boolean
        Try
            Using Connection As New SqlConnection(SQLConnectionString)
                Connection.Open()
                'ID is auto increment in database, no need to add
                Dim query As String = "INSERT INTO Record
(RoomNumber, 
 HouseCostStartDate, 
 HouseCostEndDate, 
 HouseCost, 
 Others, 
 ElectricityStartDate, 
 ElectricityEndDate, 
 ElectricityStartValue, 
 ElectricityEndValue, 
 ElectricityUsed, 
 ElectricityUnitPrice, 
 ElectricityCost, 
 SubElectricityStartDate, 
 SubElectricityEndDate, 
 SubElectricityStartValue, 
 SubElectricityEndValue, 
 SubElectricityUsed, 
 SubElectricityUnitPrice, 
 SubElectricityCost, 
 WaterStartDate, 
 WaterEndDate, 
 WaterStartValue, 
 WaterEndValue, 
 WaterUsed, 
 WaterUnitPrice, 
 WaterCost, 
 SubWaterStartDate, 
 SubWaterEndDate, 
 SubWaterStartValue, 
 SubWaterEndValue, 
 SubWaterUsed, 
 SubWaterUnitPrice, 
 SubWaterCost, 
 TotalCost)
VALUES
(@RoomNumber,
@HouseCostStartDate,
@HouseCostEndDate,
@HouseCost,
@Others,
@ElectricityStartDate,
@ElectricityEndDate,
@ElectricityStartValue,
@ElectricityEndValue,
@ElectricityUsed,
@ElectricityUnitPrice,
@ElectricityCost,
@SubElectricityStartDate,
@SubElectricityEndDate,
@SubElectricityStartValue,
@SubElectricityEndValue,
@SubElectricityUsed,
@SubElectricityUnitPrice,
@SubElectricityCost,
@WaterStartDate,
@WaterEndDate,
@WaterStartValue,
@WaterEndValue,
@WaterUsed,
@WaterUnitPrice,
@WaterCost,
@SubWaterStartDate,
@SubWaterEndDate,
@SubWaterStartValue,
@SubWaterEndValue,
@SubWaterUsed,
@SubWaterUnitPrice,
@SubWaterCost,
@TotalCost)"
                Using cmd As New SqlCommand(query, Connection)
                    'ID is auto increment in database, no need to add
                    cmd.Parameters.AddWithValue("@RoomNumber", row("RoomNumber"))
                    cmd.Parameters.AddWithValue("@HouseCostStartDate", row("HouseCostStartDate"))
                    cmd.Parameters.AddWithValue("@HouseCostEndDate", row("HouseCostEndDate"))
                    cmd.Parameters.AddWithValue("@HouseCost", row("HouseCost"))
                    cmd.Parameters.AddWithValue("@Others", row("Others"))
                    cmd.Parameters.AddWithValue("@ElectricityStartDate", row("ElectricityStartDate"))
                    cmd.Parameters.AddWithValue("@ElectricityEndDate", row("ElectricityEndDate"))
                    cmd.Parameters.AddWithValue("@ElectricityStartValue", row("ElectricityStartValue"))
                    cmd.Parameters.AddWithValue("@ElectricityEndValue", row("ElectricityEndValue"))
                    cmd.Parameters.AddWithValue("@ElectricityUsed", row("ElectricityUsed"))
                    cmd.Parameters.AddWithValue("@ElectricityUnitPrice", row("ElectricityUnitPrice"))
                    cmd.Parameters.AddWithValue("@ElectricityCost", row("ElectricityCost"))
                    cmd.Parameters.AddWithValue("@SubElectricityStartDate", row("SubElectricityStartDate"))
                    cmd.Parameters.AddWithValue("@SubElectricityEndDate", row("SubElectricityEndDate"))
                    cmd.Parameters.AddWithValue("@SubElectricityStartValue", row("SubElectricityStartValue"))
                    cmd.Parameters.AddWithValue("@SubElectricityEndValue", row("SubElectricityEndValue"))
                    cmd.Parameters.AddWithValue("@SubElectricityUsed", row("SubElectricityUsed"))
                    cmd.Parameters.AddWithValue("@SubElectricityUnitPrice", row("SubElectricityUnitPrice"))
                    cmd.Parameters.AddWithValue("@SubElectricityCost", row("SubElectricityCost"))
                    cmd.Parameters.AddWithValue("@WaterStartDate", row("WaterStartDate"))
                    cmd.Parameters.AddWithValue("@WaterEndDate", row("WaterEndDate"))
                    cmd.Parameters.AddWithValue("@WaterStartValue", row("WaterStartValue"))
                    cmd.Parameters.AddWithValue("@WaterEndValue", row("WaterEndValue"))
                    cmd.Parameters.AddWithValue("@WaterUsed", row("WaterUsed"))
                    cmd.Parameters.AddWithValue("@WaterUnitPrice", row("WaterUnitPrice"))
                    cmd.Parameters.AddWithValue("@WaterCost", row("WaterCost"))
                    cmd.Parameters.AddWithValue("@SubWaterStartDate", row("SubWaterStartDate"))
                    cmd.Parameters.AddWithValue("@SubWaterEndDate", row("SubWaterEndDate"))
                    cmd.Parameters.AddWithValue("@SubWaterStartValue", row("SubWaterStartValue"))
                    cmd.Parameters.AddWithValue("@SubWaterEndValue", row("SubWaterEndValue"))
                    cmd.Parameters.AddWithValue("@SubWaterUsed", row("SubWaterUsed"))
                    cmd.Parameters.AddWithValue("@SubWaterUnitPrice", row("SubWaterUnitPrice"))
                    cmd.Parameters.AddWithValue("@SubWaterCost", row("SubWaterCost"))
                    cmd.Parameters.AddWithValue("@TotalCost", row("TotalCost"))

                    cmd.ExecuteNonQuery()
                    Return True
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Can not save reocrd to database:" & ex.Message, ex)
            Return False
        End Try
    End Function

    Public Shared Sub ChangeRecord(recordtable As DataTable)
        Dim query As String = "SELECT * FROM dbo.Record"
        Try
            Using Connection As New SqlConnection(SQLConnectionString)
                Using Adapter As New SqlDataAdapter(query, Connection)
                    Using Builder As New SqlCommandBuilder(Adapter)
                        ' Fill only the schema (columns, PKs, constraints) from the source
                        Adapter.FillSchema(recordtable, SchemaType.Source)
                        Adapter.Update(recordtable)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Can not save changed Reocrd:" & ex.Message, ex)
        End Try
    End Sub
End Class