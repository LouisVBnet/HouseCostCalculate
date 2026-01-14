Imports System.Math
Public Class CalculateLogic

    'logic
    '核心计算公式
    Public Overloads Shared Function CostCalculate(StartValue As Integer, EndValue As Integer) As Integer
        Dim Used As Integer
        Used = EndValue - StartValue
        Return Used
    End Function

    Public Overloads Shared Function CostCalculate(StartValue As Integer, EndValue As Integer, UnitPrice As Single, DivideNum As Integer) As Single
        Dim Cost As Single
        Dim Used As Integer
        Used = EndValue - StartValue
        Cost = UnitPrice * Used / DivideNum
        Cost = Math.Round(Cost, 2, MidpointRounding.AwayFromZero)
        ' MidpointRounding.AwayFromZero:  1.235 → 1.24, 1.245 → 1.25
        Return Cost
    End Function

    Public Shared Function TotalCostCalculate(HouseCost As Single, Others As Single, EleCost As Single, SubEleCost As Single, WaterCost As Single, SubWaterCost As Single) As Single
        Dim TotalCost As Single
        TotalCost = HouseCost + Others + EleCost + SubEleCost + WaterCost + SubWaterCost
        Return TotalCost
    End Function
End Class
