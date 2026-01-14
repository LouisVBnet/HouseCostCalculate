Imports Logic.UnitPriceLogic
Imports Data.UnitPriceData
Public Class FormUnitPrice

    Private Sub FormUnitPrice_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            dgvUnitPrice.DataSource = UnitPriceTable
            dgvUnitPrice.Columns(0).ReadOnly = True
            'id column is readonly
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    'Change new price and save it to database.  If wrong,show message.
    Public Sub btnConfirm_Click(sender As Object, e As EventArgs) Handles btnConfirm.Click
        Try
            ChangeUnitPriceLogic()
            FormCalculate.DataTabletoRoomPrice()
            MessageBox.Show("Unit price is saved", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Hide()
            'FormCalculate load new unit price.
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