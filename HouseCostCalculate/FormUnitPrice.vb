Imports Logic.UnitPriceLogic
Imports DataHelper
Imports DataHelper.ConfigurationDataDLL
Imports DataHelper.UnitPriceDLL
Public Class FormUnitPrice
    Private Sub FormUnitPrice_Load(sender As Object, e As EventArgs) Handles Me.Load

        Try
            dgvUnitPrice.DataSource = GetUnitPriceLogic()
            MessageBox.Show("connect and retrive data successfully")
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    'Change new price and save it to relevant section in txt file.  If wrong,show message.
    Public Sub btnConfirm_Click(sender As Object, e As EventArgs) Handles btnConfirm.Click
        Try
            dgvUnitPrice.DataSource = UnitPriceTable
            ChangeUnitPrice()
            MessageBox.Show("Unit price is saved", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            FormCalculate.Show()
        Catch ex As Exception
            MessageBox.Show("Please input valid numbers" & ex.Message, "Input Error")
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Hide()
        FormCalculate.Show()
    End Sub
End Class