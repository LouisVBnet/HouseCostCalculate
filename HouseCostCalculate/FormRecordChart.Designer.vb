<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormRecordChart
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim ChartArea1 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New DataVisualization.Charting.ChartArea()
        Dim Legend1 As System.Windows.Forms.DataVisualization.Charting.Legend = New DataVisualization.Charting.Legend()
        Dim Series1 As System.Windows.Forms.DataVisualization.Charting.Series = New DataVisualization.Charting.Series()
        ChartCost = New DataVisualization.Charting.Chart()
        MenuStrip1 = New MenuStrip()
        ChartTitleToolStripMenuItem = New ToolStripMenuItem()
        HouseCostToolStripMenuItem = New ToolStripMenuItem()
        OtherCostToolStripMenuItem = New ToolStripMenuItem()
        ElectricityCostToolStripMenuItem = New ToolStripMenuItem()
        SubElectricityCostToolStripMenuItem = New ToolStripMenuItem()
        WaterCostToolStripMenuItem = New ToolStripMenuItem()
        SubWaterCostToolStripMenuItem = New ToolStripMenuItem()
        TotalCostToolStripMenuItem1 = New ToolStripMenuItem()
        CharTypeToolStripMenuItem = New ToolStripMenuItem()
        ColumnChartToolStripMenuItem = New ToolStripMenuItem()
        SplineChartToolStripMenuItem = New ToolStripMenuItem()
        CType(ChartCost, ComponentModel.ISupportInitialize).BeginInit()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' ChartCost
        ' 
        ChartArea1.Name = "ChartArea1"
        ChartCost.ChartAreas.Add(ChartArea1)
        ChartCost.Dock = DockStyle.Fill
        Legend1.Name = "Legend1"
        ChartCost.Legends.Add(Legend1)
        ChartCost.Location = New Point(0, 25)
        ChartCost.Name = "ChartCost"
        Series1.ChartArea = "ChartArea1"
        Series1.Legend = "Legend1"
        Series1.Name = "Series1"
        ChartCost.Series.Add(Series1)
        ChartCost.Size = New Size(1273, 653)
        ChartCost.TabIndex = 0
        ChartCost.Tag = ""
        ChartCost.Text = "ChartCost"
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.Items.AddRange(New ToolStripItem() {ChartTitleToolStripMenuItem, CharTypeToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1273, 25)
        MenuStrip1.TabIndex = 2
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' ChartTitleToolStripMenuItem
        ' 
        ChartTitleToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {HouseCostToolStripMenuItem, OtherCostToolStripMenuItem, ElectricityCostToolStripMenuItem, SubElectricityCostToolStripMenuItem, WaterCostToolStripMenuItem, SubWaterCostToolStripMenuItem, TotalCostToolStripMenuItem1})
        ChartTitleToolStripMenuItem.Name = "ChartTitleToolStripMenuItem"
        ChartTitleToolStripMenuItem.Size = New Size(79, 21)
        ChartTitleToolStripMenuItem.Text = "Chart Title"
        ' 
        ' HouseCostToolStripMenuItem
        ' 
        HouseCostToolStripMenuItem.Name = "HouseCostToolStripMenuItem"
        HouseCostToolStripMenuItem.Size = New Size(186, 22)
        HouseCostToolStripMenuItem.Text = "House Cost"
        ' 
        ' OtherCostToolStripMenuItem
        ' 
        OtherCostToolStripMenuItem.Name = "OtherCostToolStripMenuItem"
        OtherCostToolStripMenuItem.Size = New Size(186, 22)
        OtherCostToolStripMenuItem.Text = "Other Cost"
        ' 
        ' ElectricityCostToolStripMenuItem
        ' 
        ElectricityCostToolStripMenuItem.Name = "ElectricityCostToolStripMenuItem"
        ElectricityCostToolStripMenuItem.Size = New Size(186, 22)
        ElectricityCostToolStripMenuItem.Text = "Electricity Cost"
        ' 
        ' SubElectricityCostToolStripMenuItem
        ' 
        SubElectricityCostToolStripMenuItem.Name = "SubElectricityCostToolStripMenuItem"
        SubElectricityCostToolStripMenuItem.Size = New Size(186, 22)
        SubElectricityCostToolStripMenuItem.Text = "Sub Electricity Cost"
        ' 
        ' WaterCostToolStripMenuItem
        ' 
        WaterCostToolStripMenuItem.Name = "WaterCostToolStripMenuItem"
        WaterCostToolStripMenuItem.Size = New Size(186, 22)
        WaterCostToolStripMenuItem.Text = "Water Cost"
        ' 
        ' SubWaterCostToolStripMenuItem
        ' 
        SubWaterCostToolStripMenuItem.Name = "SubWaterCostToolStripMenuItem"
        SubWaterCostToolStripMenuItem.Size = New Size(186, 22)
        SubWaterCostToolStripMenuItem.Text = "Sub Water Cost"
        ' 
        ' TotalCostToolStripMenuItem1
        ' 
        TotalCostToolStripMenuItem1.Name = "TotalCostToolStripMenuItem1"
        TotalCostToolStripMenuItem1.Size = New Size(186, 22)
        TotalCostToolStripMenuItem1.Text = "Total Cost"
        ' 
        ' CharTypeToolStripMenuItem
        ' 
        CharTypeToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {ColumnChartToolStripMenuItem, SplineChartToolStripMenuItem})
        CharTypeToolStripMenuItem.Name = "CharTypeToolStripMenuItem"
        CharTypeToolStripMenuItem.Size = New Size(83, 21)
        CharTypeToolStripMenuItem.Text = "Chart Type"
        ' 
        ' ColumnChartToolStripMenuItem
        ' 
        ColumnChartToolStripMenuItem.Name = "ColumnChartToolStripMenuItem"
        ColumnChartToolStripMenuItem.Size = New Size(155, 22)
        ColumnChartToolStripMenuItem.Text = "Column Chart"
        ' 
        ' SplineChartToolStripMenuItem
        ' 
        SplineChartToolStripMenuItem.Name = "SplineChartToolStripMenuItem"
        SplineChartToolStripMenuItem.Size = New Size(155, 22)
        SplineChartToolStripMenuItem.Text = "Spline Chart"
        ' 
        ' FormRecordChart
        ' 
        AutoScaleDimensions = New SizeF(7F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1273, 678)
        Controls.Add(ChartCost)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "FormRecordChart"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FormRecordChart"
        CType(ChartCost, ComponentModel.ISupportInitialize).EndInit()
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents ChartCost As DataVisualization.Charting.Chart
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents ChartTitleToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents HouseCostToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents OtherCostToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ElectricityCostToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SubElectricityCostToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents WaterCostToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SubWaterCostToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TotalCostToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents CharTypeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ColumnChartToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SplineChartToolStripMenuItem As ToolStripMenuItem
End Class
