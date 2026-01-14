Imports DataHelper.ExportReocrdDLL

Public Class SaveRecordLogic

    'Logic
    Public Shared Sub SaveRecordLogic(RoomNumber As String,
               HouseCostStartDate As Date, HouseCostEndDate As Date, HouseCost As Single,
               Others As Single,
               EleStartDate As Date, EleEndDate As Date, EleStartValue As Integer, EleEndValue As Integer, EleUsed As Integer, EleUnitPrice As Single, EleCost As Single,
               SubEleStartDate As Date, SubEleEndDate As Date, SubEleStartValue As Integer, SubEleEndValue As Integer, SubEleUsed As Integer, SubEleUnitPrice As Single, SubEleCost As Single,
               WaterStartDate As Date, WaterEndDate As Date, WaterStartValue As Integer, WaterEndValue As Integer, WaterUsed As Integer, WaterUnitPrice As Single, WaterCost As Single,
               SubWaterStartDate As Date, SubWaterEndDate As Date, SubWaterStartValue As Integer, SubWaterEndValue As Integer, SubWaterUsed As Integer, SubWaterUnitPrice As Single, SubWaterCost As Single,
               TotalCost As Single)

        SaveRecord(RoomNumber,
               HouseCostStartDate, HouseCostEndDate, HouseCost,
               Others,
               EleStartDate, EleEndDate, EleStartValue, EleEndValue, EleUsed, EleUnitPrice, EleCost,
               SubEleStartDate, SubEleEndDate, SubEleStartValue, SubEleEndValue, SubEleUsed, SubEleUnitPrice, SubEleCost,
               WaterStartDate, WaterEndDate, WaterStartValue, WaterEndValue, WaterUsed, WaterUnitPrice, WaterCost,
               SubWaterStartDate, SubWaterEndDate, SubWaterStartValue, SubWaterEndValue, SubWaterUsed, SubWaterUnitPrice, SubWaterCost,
               TotalCost)
    End Sub
End Class