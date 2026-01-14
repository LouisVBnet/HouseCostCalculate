Imports System.IO
Imports Microsoft.Office.Interop
Imports Microsoft.Office.Interop.Excel


Public Class ExportReocrdDLL
    'data
    'create new excel file with title if the file is not exist, and then append data to the excel.
    Public Shared Sub SaveRecord(RoomNumber As String,
               HouseCostStartDate As Date, HouseCostEndDate As Date, HouseCost As Single,
               Others As Single,
               EleStartDate As Date, EleEndDate As Date, EleStartValue As Integer, EleEndValue As Integer, EleUsed As Integer, EleUnitPrice As Single, EleCost As Single,
               SubEleStartDate As Date, SubEleEndDate As Date, SubEleStartValue As Integer, SubEleEndValue As Integer, SubEleUsed As Integer, SubEleUnitPrice As Single, SubEleCost As Single,
               WaterStartDate As Date, WaterEndDate As Date, WaterStartValue As Integer, WaterEndValue As Integer, WaterUsed As Integer, WaterUnitPrice As Single, WaterCost As Single,
               SubWaterStartDate As Date, SubWaterEndDate As Date, SubWaterStartValue As Integer, SubWaterEndValue As Integer, SubWaterUsed As Integer, SubWaterUnitPrice As Single, SubWaterCost As Single,
               TotalCost As Single)

        Dim DataSaveFile As String = "F:\DataSave\DataSave.xlsx"
        Dim ExcelApp As New Excel.Application
        Dim WorkBook As Excel.Workbook
        Dim WorkSheet As Excel.Worksheet

        Dim TitleString As String() = {
               "RoomNumber",
               "HouseCostStartDate", "HouseCostEndDate", "HouseCost",
               "Others",
               "EleStartDate", "EleEndDate", "EleStartValue", "EleEndValue", "EleUsed", "EleUnitePrice", "EleCost",
               "SubEleStartDate", "SubEleEndDate", "SubEleStartValue", "SubEleEndValue", "SubEleUsed", "EleUnitPrice", "SubEleCost",
               "WaterStartDate", "WaterEndDate", "WaterStartValue", "WaterEndValue", "WaterUsed", "WaterUnitPrice", "WaterCost",
               "SubWaterStartDate", "SubWaterEndDate", "SubWaterStartValue", "SubWaterEndValue", "SubWaterUsed", "WaterUnitPrice", "SubWaterCost",
               "TotalCost"}
        Dim DataString As String() = {RoomNumber,
               HouseCostStartDate, HouseCostEndDate, HouseCost,
               Others,
               EleStartDate, EleEndDate, EleStartValue, EleEndValue, EleUsed, EleUnitPrice, EleCost,
               SubEleStartDate, SubEleEndDate, SubEleStartValue, SubEleEndValue, SubEleUsed, SubEleUnitPrice, SubEleCost,
               WaterStartDate, WaterEndDate, WaterStartValue, WaterEndValue, WaterUsed, WaterUnitPrice, WaterCost,
               SubWaterStartDate, SubWaterEndDate, SubWaterStartValue, SubWaterEndValue, SubWaterUsed, SubWaterUnitPrice, SubWaterCost,
               TotalCost}
        If Not File.Exists(DataSaveFile) Then
            WorkBook = ExcelApp.Workbooks.Add()
            WorkSheet = WorkBook.Sheets(1)
            For j As Integer = 0 To (TitleString.Count - 1) Step 1
                WorkSheet.Cells(1, j + 1) = TitleString(j)
            Next j
            WorkBook.Close(True, DataSaveFile)
        End If


        WorkBook = ExcelApp.Workbooks.Open(DataSaveFile)
        WorkSheet = WorkBook.Sheets(1)
        'determine the lastrow that has been used
        Dim LastRow As Integer = WorkSheet.Cells(WorkSheet.Rows.Count, 1).End(Excel.XlDirection.xlUp).Row
        For i As Integer = 0 To (DataString.Count - 1) Step 1
            WorkSheet.Cells(LastRow + 1, i + 1) = DataString(i)
        Next i
        WorkBook.Save()
        WorkBook.Close()

        If ExcelApp IsNot Nothing Then
            ExcelApp.Quit()
            System.Runtime.InteropServices.Marshal.ReleaseComObject(ExcelApp)
            ExcelApp = Nothing
        End If
    End Sub



End Class

