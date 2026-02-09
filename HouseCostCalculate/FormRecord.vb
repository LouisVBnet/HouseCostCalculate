Imports ClosedXML.Excel
Imports Logic.RecordLogic
Imports Data.RecordData
Imports Data.FilePathData

Public Class FormRecord

    'load record data: database>>datatable>>datagridview
    Private Sub FormRecord_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            GetRecordLogic()
            dgvRecord.DataSource = RecordTable
            dgvRecord.Visible = True
            dgvRecord.ReadOnly = True
            dgvRecord.AllowUserToAddRows = False
            dgvRecord.AllowUserToDeleteRows = False
            dgvRecord.AutoResizeColumns()

            AddRowToolStripMenuItem.Enabled = False
            DeleteRowToolStripMenuItem.Enabled = False
            SaveChangeToolStripMenuItem.Enabled = False
            ExportReordToolStripMenuItem.Enabled = True
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load record fail", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        FormRecordChart.Show()
    End Sub

    'export record to excel
    Private Sub ExportReordToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExportReordToolStripMenuItem.Click
        Dim excel As New XLWorkbook()
        excel.Worksheets.Add(RecordTable, "Record")
        Try
            excel.SaveAs(DataSaveExcelFilePath)
            MessageBox.Show("Export record successfully to " & DataSaveExcelFilePath, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Export record fail: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    'edit record: enable datagridview edit, enable add/delete/save menu
    Private Sub EditToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EditToolStripMenuItem.Click
        MessageBox.Show("You are going to edit the record now. After editing, please click 'Save Change' to save the changes to database.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
        dgvRecord.ReadOnly = False
        dgvRecord.Columns("ID").ReadOnly = True
        AddRowToolStripMenuItem.Enabled = True
        DeleteRowToolStripMenuItem.Enabled = True
        SaveChangeToolStripMenuItem.Enabled = True
        ExportReordToolStripMenuItem.Enabled = False
    End Sub

    'save changes: datagridview>>datatable>>database
    Private Sub SaveChangeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveChangeToolStripMenuItem.Click
        Try
            dgvRecord.EndEdit()
            If dgvRecord.IsCurrentRowDirty Then
                dgvRecord.CommitEdit(DataGridViewDataErrorContexts.Commit)
            End If
            ChangeRecordLogic(RecordTable)
            MessageBox.Show("Changes saved successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            AddRowToolStripMenuItem.Enabled = False
            DeleteRowToolStripMenuItem.Enabled = False
            ExportReordToolStripMenuItem.Enabled = True
        Catch ex As Exception
            MessageBox.Show("Save changes fail: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    'add new row id incrementally
    Private Sub AddRowToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddRowToolStripMenuItem.Click
        Dim LastID As Integer = Integer.Parse(RecordTable.Rows(RecordTable.Rows.Count - 1).Item("ID").ToString())
        Dim newRow As DataRow = RecordTable.NewRow()
        newRow("ID") = LastID + 1
        RecordTable.Rows.Add(newRow)
    End Sub

    'delete selected row
    Private Sub DeleteRowToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DeleteRowToolStripMenuItem.Click
        If dgvRecord.CurrentRow Is Nothing Then
            MessageBox.Show("Please select a row to delete.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim result As DialogResult = MessageBox.Show("You are going to delete the selected record now.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
        If result = DialogResult.OK Then
            RecordTable.Rows.RemoveAt(dgvRecord.CurrentRow.Index)
        End If
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Me.Hide()
        FormCalculate.Show()
    End Sub

    Private Sub ViewChartToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ViewChartToolStripMenuItem.Click
        FormRecordChart.Show()
    End Sub
End Class