Imports System.Data
Imports System.Windows.Forms.DataVisualization
Imports System.Windows.Forms.DataVisualization.Charting
Imports Data.RecordData

Public Class FormRecordChart
    Dim Series As New Charting.Series
    Sub ShowChartCost(ChartTitle As String, XTitle As String, YTtitle As String, ReoctdTableDateTitle As String, RecordTableCostValueTile As String)
        ChartCost.Series.Clear()
        ChartCost.Titles.Clear()
        Try
            'sort by date
            Dim SortViewDate As New DataView(RecordTable)
            SortViewDate.Sort = ReoctdTableDateTitle & " ASC"

            ChartCost.Titles.Add(ChartTitle)
            Series.XValueMember = XTitle
            Series.YValueMembers = YTtitle
            ChartCost.Series.Add(Series)

            ChartCost.DataSource = SortViewDate
            ChartCost.DataBind()
            For Each row In RecordTable.Rows
                Dim DateValue As Date = SortViewDate.Table.Rows(RecordTable.Rows.IndexOf(row))(ReoctdTableDateTitle)
                Dim CostValue As Single = Convert.ToSingle(row(RecordTableCostValueTile))
                If （Not DateValue = Date.MinValue） AndAlso (CostValue <> 0) Then
                    Dim DataPointIndex As Integer = Series.Points.AddXY(DateValue, CostValue)
                    Dim DataPoint As DataPoint = Series.Points(DataPointIndex)
                End If
            Next
        Catch ex As Exception
            MessageBox.Show("Load chart data fail: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ColumnChartToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ColumnChartToolStripMenuItem.Click
        Series.ChartType = Charting.SeriesChartType.Column
    End Sub

    Private Sub SplineChartToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SplineChartToolStripMenuItem.Click
        Series.ChartType = Charting.SeriesChartType.Spline
    End Sub

    Private Sub HouseCostToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HouseCostToolStripMenuItem.Click
        ShowChartCost("House Cost Chart", "HouseCostStartDate", "HouseCost", "HouseCostStartDate", "HouseCost")
    End Sub

    Private Sub OtherCostToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles OtherCostToolStripMenuItem.Click
        ShowChartCost("Others Cost Chart", "HouseCostStartDate", "Others", "HouseCostStartDate", "Others")
    End Sub

    Private Sub ElectricityCostToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ElectricityCostToolStripMenuItem.Click
        ShowChartCost("Electricity Cost Chart", "ElectricityStartDate", "ElectricityCost", "ElectricityStartDate", "ElectricityCost")
    End Sub

    Private Sub SubElectricityCostToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SubElectricityCostToolStripMenuItem.Click
        ShowChartCost("SubElectricity Cost Chart", "SubElectricityStartDate", "SubElectricityCost", "SubElectricityStartDate", "SubElectricityCost")
    End Sub

    Private Sub WaterCostToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles WaterCostToolStripMenuItem.Click
        ShowChartCost("Water Cost Chart", "WaterStartDate", "WaterCost", "WaterStartDate", "WaterCost")
    End Sub
    Private Sub SubWaterCostToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SubWaterCostToolStripMenuItem.Click
        ShowChartCost("SubWater Cost Chart", "SubWaterStartDate", "SubWaterCost", "SubWaterStartDate", "SubWaterCost")
    End Sub

    Private Sub TotalCostToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles TotalCostToolStripMenuItem1.Click
        ShowChartCost("Total Cost Chart", "HouseCostStartDate", "TotalCost", "HouseCostStartDate", "TotalCost")
    End Sub
End Class