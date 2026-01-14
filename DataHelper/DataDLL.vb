Imports System.IO
Imports Data
Imports Data.ConnectionStringData

Public Class ConfigurationDataDLL
    'public filepath,save modified configuration data into txt file.
    'public variable,get and store configuration data from txt file.
    Public Shared configfilepath As String = "F:\DataSave\Configuration.txt"
    Public Shared GetPhoneNumber As String = ""
    Public Shared GetUserName As String = ""
    Public Shared GetPassword As String = ""
    Public Shared GetElectricityUnitPrice As Single = 0
    Public Shared GetWaterUnitPrice As Single = 0
    Public Shared GetRoomEastFee As Integer = 0
    Public Shared GetRoomSouthFee As Integer = 0
    Public Shared GetRoomWestFee As Integer = 0

    'If the configuration file doesn't exit, then create a new one.
    Public Shared Sub CreateNewDataFile()
        Using sw As New StreamWriter(ConfigFilePath, append:=False, Text.Encoding.UTF8)
            Dim strarrays As String() = New String() {"[Login]", "PhoneNumber=152", "UserName=Admin", "Password=Admin", "[UnitPrice]", "ElectricityUnitPrice=1.2", "WaterUnitPrice=7", "[HouseFee]", "RoomEastFee=500", "RoomSouthFee=430", "RoomWestFee=350"}
            For Each str As String In strarrays
                sw.WriteLine(str)
            Next
        End Using
    End Sub

    Public Shared Sub GetConfigurationData()
        Using Reader As New StreamReader(ConfigFilePath)
            Dim ReadLine As String
            While Not (Reader.EndOfStream)
                ReadLine = Reader.ReadLine()
                Select Case True
                    Case ReadLine.StartsWith("PhoneNumber=")
                        GetPhoneNumber = ReadLine.Substring("PhoneNumber=".Length).Trim()
                    Case ReadLine.StartsWith("UserName=")
                        GetUserName = ReadLine.Substring("UserName=".Length).Trim()
                    Case ReadLine.StartsWith("Password=")
                        GetPassword = ReadLine.Substring("Password=".Length).Trim()
                    Case ReadLine.StartsWith("ElectricityUnitPrice=")
                        GetElectricityUnitPrice = ReadLine.Substring("ElectricityUnitPrice=".Length).Trim()
                    Case ReadLine.StartsWith("WaterUnitPrice=")
                        GetWaterUnitPrice = ReadLine.Substring("WaterUnitPrice=".Length).Trim()
                    Case ReadLine.StartsWith("RoomEastFee=")
                        GetRoomEastFee = ReadLine.Substring("RoomEastFee=".Length).Trim()
                    Case ReadLine.StartsWith("RoomSouthFee=")
                        GetRoomSouthFee = ReadLine.Substring("RoomSouthFee=".Length).Trim()
                    Case ReadLine.StartsWith("RoomWestFee=")
                        GetRoomWestFee = ReadLine.Substring("RoomWestFee=".Length).Trim()
                End Select
            End While
        End Using
    End Sub



    'public variable,save changed configuration data into txt file.
    Public Shared NewPhoneNumber As String
    Public Shared NewUserName As String
    Public Shared NewPassword As String
    Public Shared NewElectricitytUnitPrice As Single
    Public Shared NewWaterUnitPrice As Single
    Public Shared NewRoomEastFee As Integer
    Public Shared NewRoomWestFee As Integer
    Public Shared NewRoomSouthFee As Integer
    Public Shared Sub SaveAdminData(newphonenumber, NewUserName, NewPassword)
        Dim Readlines As List(Of String) = File.ReadAllLines(ConfigFilePath).ToList()
        For i As Integer = 0 To (Readlines.Count - 1) Step 1
            If Readlines(i).StartsWith("PhoneNumber=") Then
                Readlines(i) = "PhoneNumber=" & newphonenumber
            ElseIf Readlines(i).StartsWith("UserName=") Then
                Readlines(i) = "UserName=" & NewUserName
            ElseIf Readlines(i).StartsWith("Password=") Then
                Readlines(i) = "Password=" & NewPassword
            End If
        Next i
        File.WriteAllLines(ConfigFilePath, Readlines)
    End Sub

    Public Shared Sub SaveUnitPrice()
        Dim Readlines As List(Of String) = File.ReadAllLines(ConfigFilePath).ToList()
        For i As Integer = 0 To (Readlines.Count - 1) Step 1
            If Readlines(i).StartsWith("RoomEastFee=") Then
                Readlines(i) = "RoomEastFee=" & NewRoomEastFee
            ElseIf Readlines(i).StartsWith("RoomSouthFee=") Then
                Readlines(i) = "RoomSouthFee=" & NewRoomSouthFee
            ElseIf Readlines(i).StartsWith("RoomWestFee=") Then
                Readlines(i) = "RoomWestFee=" & NewRoomWestFee
            ElseIf Readlines(i).StartsWith("ElectricityUnitPrice=") Then
                Readlines(i) = "ElectricityUnitPrice=" & NewElectricitytUnitPrice
            ElseIf Readlines(i).StartsWith("WaterUnitPrice=") Then
                Readlines(i) = "WaterUnitPrice=" & NewWaterUnitPrice
            End If
        Next i
        File.WriteAllLines(ConfigFilePath, Readlines)
    End Sub
End Class

