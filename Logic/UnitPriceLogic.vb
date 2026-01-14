Imports System.Data
Imports Data
Imports DataHelper
Imports DataHelper.UnitPriceDLL

Public Class UnitPriceLogic
    Public Shared Function GetUnitPriceLogic() As DataTable
        GetUnitPrice()
        Return UnitPriceTable
    End Function

    Public Shared Function ChangeUnitPriceLogic()
        ChangeUnitPrice()
        Return UnitPriceTable
    End Function

End Class