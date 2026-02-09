Imports Data.RecordData
Imports Logic.RecordLogic
Public Class FormRecordSubmit

    Private Sub FormSubmitRecord_Activated(sender As Object, e As EventArgs) Handles Me.Activated
        dgvSubmitRecord.DataSource = RecordTableSubmit
    End Sub
End Class