Imports System.Data
Imports DataHelper.UnitPriceDLL
Imports Data.UnitPriceData

Public Class UnitPriceLogic
    Public Shared Function GetUnitPriceLogic() As DataTable
        GetUnitPrice()
        Return UnitPriceTable
    End Function

    Public Shared Sub ChangeUnitPriceLogic()
        ChangeUnitPrice()
    End Sub

End Class