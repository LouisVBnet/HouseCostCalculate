Imports Logic
Imports Logic.CalculateLogic
Imports Logic.UnitPriceLogic
Imports Logic.RecordLogic
Imports Data.UnitPriceData
Imports Data.RecordData

Public Class FormCalculate
    Dim RoomEastUnitPrice As Integer
    Dim RoomSouthUnitPrice As Integer
    Dim RoomWestUnitPrice As Integer
    Dim ElectricityUnitPrice As Single
    Dim WaterUnitPrice As Single

    Dim EleCostDivideNum As Integer
    Dim SubEleCostDivideNum As Integer
    Dim WaterCostDivideNum As Integer
    Dim SubWaterCostDivideNum As Integer

    '   Dim idincrease As Integer = 1

    'ui
    Private Sub FormCalculate_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtRoomNumber.SelectedIndex = 0
        txtOthers.Text = 0

        txtEleStartValue.Text = 0
        txtEleEndValue.Text = 0

        txtSubEleStartValue.Text = 0
        txtSubEleEndValue.Text = 0

        txtWaterStartValue.Text = 0
        txtWaterEndValue.Text = 0

        txtSubWaterStartValue.Text = 0
        txtSubWaterEndValue.Text = 0

        'load unit price from UnitPrice DataTable
        GetUnitPriceLogic()
        DataTabletoRoomPrice()

        'initialize RecordTable, get schema column names from database
        InitializeRecordTableLogic()
        RecordTableSubmit.Columns("ID").ReadOnly = False
        'binding unit price to textbox,so when unit price datatable is changed, it will be updated here automatically.   
        txtEleUnitePrice.DataBindings.Add("Text", UnitPriceTable.DefaultView, "ElectricityUnitPrice", True, DataSourceUpdateMode.Never, 0.00)
        txtSubEleUnitPrice.DataBindings.Add("Text", UnitPriceTable.DefaultView, "ElectricityUnitPrice", True, DataSourceUpdateMode.Never, 0.00)
        txtWaterUnitPrice.DataBindings.Add("Text", UnitPriceTable.DefaultView, "WaterUnitPrice", True, DataSourceUpdateMode.Never, 0.00)
        txtSubWaterUnitPrice.DataBindings.Add("Text", UnitPriceTable.DefaultView, "WaterUnitPrice", True, DataSourceUpdateMode.Never, 0.00)

        btnSavedata.Enabled = False
        SaveDataToolStripMenuItem.Enabled = False
    End Sub

    Public Sub DataTabletoRoomPrice()
        RoomEastUnitPrice = Convert.ToInt32(UnitPriceTable.Rows(0)("RoomEastUnitPrice"))
        RoomSouthUnitPrice = Convert.ToInt32(UnitPriceTable.Rows(0)("RoomSouthUnitPrice"))
        RoomWestUnitPrice = Convert.ToInt32(UnitPriceTable.Rows(0)("RoomWestUnitPrice"))
    End Sub

    'label information
    Private Sub txtRoomNumber_SelectedIndexChanged(sender As Object, e As EventArgs) Handles txtRoomNumber.SelectedIndexChanged
        Select Case txtRoomNumber.SelectedIndex
                '0,101RoomEast
            Case 0
                txtHouseCost.Text = RoomEastUnitPrice
                lblSubEleCost.Text = "SubEleCost/2"
                lblWaterCost.Text = "WaterCost/2"
                lblSubWaterCost.Text = "SubWaterCost/2"

                EleCostDivideNum = 1
                SubEleCostDivideNum = 2
                WaterCostDivideNum = 2
                SubWaterCostDivideNum = 2
                 '1,102RoomSouth
            Case 1
                txtHouseCost.Text = RoomSouthUnitPrice
                lblSubEleCost.Text = "SubEleCost"
                lblWaterCost.Text = "WaterCost"
                lblSubWaterCost.Text = "SubWaterCost"

                EleCostDivideNum = 1
                SubEleCostDivideNum = 1
                WaterCostDivideNum = 1
                SubWaterCostDivideNum = 1
                 '2,103RoomWest
            Case 2
                txtHouseCost.Text = RoomWestUnitPrice
                lblSubEleCost.Text = "SubEleCost/2"
                lblWaterCost.Text = "WaterCost/2"
                lblSubWaterCost.Text = "SubWaterCost/2"

                EleCostDivideNum = 1
                SubEleCostDivideNum = 2
                WaterCostDivideNum = 2
                SubWaterCostDivideNum = 2
        End Select
    End Sub

    'call calculate logic
    Private Sub txtTotalCost_Click(sender As Object, e As EventArgs) Handles txtTotalCost.Click
        Try
            'Calculate main room electricity
            txtEleUsed.Text = CostCalculate(txtEleStartValue.Text, txtEleEndValue.Text)
            txtEleCost.Text = CostCalculate(txtEleStartValue.Text, txtEleEndValue.Text, txtEleUnitePrice.Text, EleCostDivideNum)

            'Calculate sub room electricity
            'Sub room electricity is divided by 2, RoomEast(index=0) and Room West(index=2).
            txtSubEleUsed.Text = CostCalculate(txtSubEleStartValue.Text, txtSubEleEndValue.Text)
            txtSubEleCost.Text = CostCalculate(txtSubEleStartValue.Text, txtSubEleEndValue.Text, txtSubEleUnitPrice.Text, SubEleCostDivideNum)

            'Calculate main room water
            'Main room water is divided by 2, RoomEast(index=0) and Room West(index=2).
            txtWaterUsed.Text = CostCalculate(txtWaterStartValue.Text, txtWaterEndValue.Text)
            txtWaterCost.Text = CostCalculate(txtWaterStartValue.Text, txtWaterEndValue.Text, txtWaterUnitPrice.Text, WaterCostDivideNum)

            'Calculate sub room water
            'Sub room water is divided by 2, RoomEast(index=0) and Room West(index=2).
            txtSubWaterUsed.Text = CostCalculate(txtSubWaterStartValue.Text, txtSubWaterEndValue.Text)
            txtSubWaterCost.Text = CostCalculate(txtSubWaterStartValue.Text, txtSubWaterEndValue.Text, txtSubWaterUnitPrice.Text, SubWaterCostDivideNum)

            'Calculate total cost
            txtTotalCost.Text = TotalCostCalculate(txtHouseCost.Text, txtOthers.Text, txtEleCost.Text, txtSubEleCost.Text, txtWaterCost.Text, txtSubWaterCost.Text)
        Catch ex As FormatException
            MessageBox.Show("Please input valid numbers in all fields", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("An error occurs, please check the input nubmers", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub



    Private Sub btnSubmitData_Click(sender As Object, e As EventArgs) Handles btnSubmitData.Click
        FormRecordSubmit.Show()
        btnSavedata.Enabled = True
        SaveDataToolStripMenuItem.Enabled = True
        Dim rows As DataRow = RecordTableSubmit.NewRow()
        'add data to datatable row
        rows("RoomNumber") = txtRoomNumber.Text
        rows("HouseCostStartDate") = HouseCostStartDate.Value
        rows("HouseCostEndDate") = HouseCostEndDate.Value
        rows("HouseCost") = txtHouseCost.Text
        rows("Others") = txtOthers.Text
        rows("ElectricityStartDate") = EleStartDate.Value
        rows("ElectricityEndDate") = EleEndDate.Value
        rows("ElectricityStartValue") = txtEleStartValue.Text
        rows("ElectricityEndValue") = txtEleEndValue.Text
        rows("ElectricityUsed") = txtEleUsed.Text
        rows("ElectricityUnitPrice") = txtEleUnitePrice.Text
        rows("ElectricityCost") = txtEleCost.Text
        rows("SubElectricityStartDate") = SubEleStartDate.Value
        rows("SubElectricityEndDate") = SubEleEndDate.Value
        rows("SubElectricityStartValue") = txtSubEleStartValue.Text
        rows("SubElectricityEndValue") = txtSubEleEndValue.Text
        rows("SubElectricityUsed") = txtSubEleUsed.Text
        rows("SubElectricityUnitPrice") = txtSubEleUnitPrice.Text
        rows("SubElectricityCost") = txtSubEleCost.Text
        rows("WaterStartDate") = WaterStartDate.Value
        rows("WaterEndDate") = WaterEndDate.Value
        rows("WaterStartValue") = txtWaterStartValue.Text
        rows("WaterEndValue") = txtWaterEndValue.Text
        rows("WaterUsed") = txtWaterUsed.Text
        rows("WaterUnitPrice") = txtWaterUnitPrice.Text
        rows("WaterCost") = txtWaterCost.Text
        rows("SubWaterStartDate") = SubWaterStartDate.Value
        rows("SubWaterEndDate") = SubWaterEndDate.Value
        rows("SubWaterStartValue") = txtSubWaterStartValue.Text
        rows("SubWaterEndValue") = txtSubWaterEndValue.Text
        rows("SubWaterUsed") = txtSubWaterUsed.Text
        rows("SubWaterUnitPrice") = txtSubWaterUnitPrice.Text
        rows("SubWaterCost") = txtSubWaterCost.Text
        rows("TotalCost") = txtTotalCost.Text

        RecordTableSubmit.Rows.Add(rows)
    End Sub

    Private Sub btnSavedata_Click(sender As Object, e As EventArgs) Handles btnSavedata.Click
        btnSavedata.Enabled = False
        SaveDataToolStripMenuItem.Enabled = False
        Try
            ChangeRecordLogic(RecordTableSubmit)
            MessageBox.Show("Save record to database successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            RecordTableSubmit.Clear()
        Catch ex As Exception
            MessageBox.Show("Can not save data to the database" & ex.Message, "Save fail", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SaveDataToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveDataToolStripMenuItem.Click
        btnSavedata.PerformClick()
    End Sub
    Private Sub ViewRecordToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ViewRecordToolStripMenuItem.Click
        Me.Hide()
        FormRecord.Show()
    End Sub

    Private Sub EditRoomUserToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EditRoomUserToolStripMenuItem.Click
        FormRoomUser.Show()
    End Sub

    Private Sub ChangeUnitPriceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ChangeUnitPriceToolStripMenuItem.Click
        FormUnitPrice.Show()
    End Sub

    Private Sub ChangePasswordToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ChangePasswordToolStripMenuItem1.Click
        Me.Hide()
        FormPassword.Show()
    End Sub

    Private Sub txtHouseCost_GotFocus(sender As Object, e As EventArgs) Handles txtHouseCost.GotFocus
        txtHouseCost.SelectAll()
    End Sub
    Private Sub txtOthers_GotFocus(sender As Object, e As EventArgs) Handles txtOthers.GotFocus
        txtOthers.SelectAll()
    End Sub
    Private Sub txtEleStartValue_GotFocus(sender As Object, e As EventArgs) Handles txtEleStartValue.GotFocus
        txtEleStartValue.SelectAll()
    End Sub
    Private Sub txtEleEndValue_GotFocus(sender As Object, e As EventArgs) Handles txtEleEndValue.GotFocus
        txtEleEndValue.SelectAll()
    End Sub
    Private Sub txtSubEleStartValue_GotFocus(sender As Object, e As EventArgs) Handles txtSubEleStartValue.GotFocus
        txtSubEleStartValue.SelectAll()
    End Sub
    Private Sub txtSubEleEndValue_GotFocus(sender As Object, e As EventArgs) Handles txtSubEleEndValue.GotFocus
        txtSubEleEndValue.SelectAll()
    End Sub
    Private Sub txtWaterStartValue_GotFocus(sender As Object, e As EventArgs) Handles txtWaterStartValue.GotFocus
        txtWaterStartValue.SelectAll()
    End Sub
    Private Sub txtWaterEndValue_GotFocus(sender As Object, e As EventArgs) Handles txtWaterEndValue.GotFocus
        txtWaterEndValue.SelectAll()
    End Sub
    Private Sub txtSubWaterStartValue_GotFocus(sender As Object, e As EventArgs) Handles txtSubWaterStartValue.GotFocus
        txtSubWaterStartValue.SelectAll()
    End Sub
    Private Sub txtSubWaterEndValue_GotFocus(sender As Object, e As EventArgs) Handles txtSubWaterEndValue.GotFocus
        txtSubWaterEndValue.SelectAll()
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Me.Hide()
        FormLogin.Close()
        'start form is formlogin, close the start form will close the whole application.
    End Sub
End Class