Imports System.Data
Imports DataHelper.RoomUserDLL
Imports Data.RoomUserData


Public Class RoomUserLogic
    Public Shared Sub InitializeRoomUserTableLogic()
        'initialize RecordTable, get schema column names from database
        InitializeRoomUserTable()
    End Sub

    Public Shared Function GetRoomUserLogic() As DataTable
        GetRoomUser()
        Return RoomUserTable
    End Function

    Public Shared Sub SaveRoomUserLogic(row As DataRow)
        SaveRoomUser(row)
    End Sub

    Public Shared Sub ChangeRoomUserLogic()
        ChangeRoomUser()
    End Sub
End Class