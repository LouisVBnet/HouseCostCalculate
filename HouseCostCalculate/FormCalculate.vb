Imports Logic.CalculateLogic
Imports Logic.SaveRecordLogic
Imports DataHelper.ConfigurationDataDLL
Imports DataHelper.ExportReocrdDLL
Imports CalculateBussiness

Public Class FormCalculate
    Dim EleCostDivideNum As Integer
    Dim SubEleCostDivideNum As Integer
    Dim WaterCostDivideNum As Integer
    Dim SubWaterCostDivideNum As Integer

    'ui
    Private Sub FormCalculate_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Initialize the input value when load.
        Initialize()
    End Sub
    Public Sub Initialize()
        txtRoomNumber.SelectedIndex = 0

        txtEleUnitePrice.Text = GetElectricityUnitPrice
        txtSubEleUnitPrice.Text = GetElectricityUnitPrice
        txtWaterUnitPrice.Text = GetWaterUnitPrice
        txtSubWaterUnitPrice.Text = GetWaterUnitPrice

        txtHouseCost.Text = 500
        txtOthers.Text = 0

        txtEleStartValue.Text = 0
        txtEleEndValue.Text = 0

        txtSubEleStartValue.Text = 0
        txtSubEleEndValue.Text = 0

        txtWaterStartValue.Text = 0
        txtWaterEndValue.Text = 0

        txtSubWaterStartValue.Text = 0
        txtSubWaterEndValue.Text = 0
    End Sub

    '0,101RoomEast
    '1,102RoomSouth
    '2,103RoomWest
    'label information
    Private Sub txtRoomNumber_SelectedIndexChanged(sender As Object, e As EventArgs) Handles txtRoomNumber.SelectedIndexChanged
        Select Case txtRoomNumber.SelectedIndex
            Case 0
                txtHouseCost.Text = GetRoomEastFee
                lblSubEleCost.Text = "SubEleCost/2"
                lblWaterCost.Text = "WaterCost/2"
                lblSubWaterCost.Text = "SubWaterCost/2"

                EleCostDivideNum = 1
                SubEleCostDivideNum = 2
                WaterCostDivideNum = 2
                SubWaterCostDivideNum = 2
            Case 1
                txtHouseCost.Text = GetRoomSouthFee
                lblSubEleCost.Text = "SubEleCost"
                lblWaterCost.Text = "WaterCost"
                lblSubWaterCost.Text = "SubWaterCost"

                EleCostDivideNum = 1
                SubEleCostDivideNum = 1
                WaterCostDivideNum = 1
                SubWaterCostDivideNum = 1
            Case 2
                txtHouseCost.Text = GetRoomWestFee
                lblSubEleCost.Text = "SubEleCost/2"
                lblWaterCost.Text = "WaterCost/2"
                lblSubWaterCost.Text = "SubWaterCost/2"

                EleCostDivideNum = 1
                SubEleCostDivideNum = 2
                WaterCostDivideNum = 2
                SubWaterCostDivideNum = 2
        End Select
    End Sub

    Private Sub ChangeUnitPriceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ChangeUnitPriceToolStripMenuItem.Click
        FormUnitPrice.Show()
    End Sub

    Private Sub EditUsersToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles EditUsersToolStripMenuItem1.Click
        FormAdmin.Show()
    End Sub

    Private Sub btnSaveData_Click(sender As Object, e As EventArgs) Handles btnSaveData.Click
        SaveData()
    End Sub

    Private Sub SaveDataToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveDataToolStripMenuItem.Click
        SaveData()
    End Sub
    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Me.Close()
        FormLogin.Close()
        'start form is formlogin, close the start form will close the whole application.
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





    'save record data
    Private Sub SaveData()
        Try
            SaveRecord(txtRoomNumber.Text,
               HouseCostStartDate.Value, HouseCostEndDate.Value, txtHouseCost.Text,
               txtOthers.Text,
               EleStartDate.Value, EleEndDate.Value, txtEleStartValue.Text, txtEleEndValue.Text, txtEleUsed.Text, txtEleUnitePrice.Text, txtEleCost.Text,
               SubEleStartDate.Value, SubEleEndDate.Value, txtSubEleStartValue.Text, txtSubEleEndValue.Text, txtSubEleUsed.Text, txtSubEleUnitPrice.Text, txtSubEleCost.Text,
               WaterStartDate.Value, WaterEndDate.Value, txtWaterStartValue.Text, txtWaterEndValue.Text, txtWaterUsed.Text, txtWaterUnitPrice.Text, txtWaterCost.Text,
               SubWaterStartDate.Value, SubWaterEndDate.Value, txtSubWaterStartValue.Text, txtSubWaterEndValue.Text, txtSubWaterUsed.Text, txtSubWaterUnitPrice.Text, txtSubWaterCost.Text,
               txtTotalCost.Text)
            MessageBox.Show("Save record successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Can not save data to excel file" & ex.Message, "Sava fail", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class