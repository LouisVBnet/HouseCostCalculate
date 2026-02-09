<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormCalculate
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
        EleEndDate = New DateTimePicker()
        EleStartDate = New DateTimePicker()
        txtEleCost = New TextBox()
        Label70 = New Label()
        txtEleUnitePrice = New TextBox()
        Label71 = New Label()
        txtEleUsed = New TextBox()
        Label72 = New Label()
        txtEleEndValue = New TextBox()
        Label73 = New Label()
        txtEleStartValue = New TextBox()
        Label74 = New Label()
        txtOthers = New TextBox()
        Label75 = New Label()
        HouseCostEndDate = New DateTimePicker()
        HouseCostStartDate = New DateTimePicker()
        txtHouseCost = New TextBox()
        Label76 = New Label()
        SubWaterEndDate = New DateTimePicker()
        SubWaterStartDate = New DateTimePicker()
        txtSubWaterUsed = New TextBox()
        Label77 = New Label()
        txtSubWaterEndValue = New TextBox()
        Label78 = New Label()
        txtSubWaterStartValue = New TextBox()
        Label79 = New Label()
        WaterEndDate = New DateTimePicker()
        WaterStartDate = New DateTimePicker()
        SubEleEndDate = New DateTimePicker()
        SubEleStartDate = New DateTimePicker()
        txtWaterCost = New TextBox()
        lblWaterCost = New Label()
        txtWaterUnitPrice = New TextBox()
        Label81 = New Label()
        txtWaterUsed = New TextBox()
        Label82 = New Label()
        txtWaterEndValue = New TextBox()
        Label83 = New Label()
        txtWaterStartValue = New TextBox()
        Label84 = New Label()
        txtSubEleCost = New TextBox()
        lblSubEleCost = New Label()
        txtSubEleUnitPrice = New TextBox()
        Label86 = New Label()
        txtSubEleUsed = New TextBox()
        Label87 = New Label()
        txtSubEleEndValue = New TextBox()
        Label88 = New Label()
        txtSubEleStartValue = New TextBox()
        Label89 = New Label()
        txtTotalCost = New TextBox()
        Label90 = New Label()
        txtSubWaterCost = New TextBox()
        lblSubWaterCost = New Label()
        txtSubWaterUnitPrice = New TextBox()
        Label92 = New Label()
        txtRoomNumber = New ComboBox()
        Label96 = New Label()
        btnSavedata = New Button()
        MenuStrip1 = New MenuStrip()
        FileToolStripMenuItem = New ToolStripMenuItem()
        SaveDataToolStripMenuItem = New ToolStripMenuItem()
        ExitToolStripMenuItem = New ToolStripMenuItem()
        ViewToolStripMenuItem = New ToolStripMenuItem()
        ViewRecordToolStripMenuItem = New ToolStripMenuItem()
        EditToolStripMenuItem = New ToolStripMenuItem()
        EditRoomUserToolStripMenuItem = New ToolStripMenuItem()
        ChangeUnitPriceToolStripMenuItem = New ToolStripMenuItem()
        ChangePasswordToolStripMenuItem1 = New ToolStripMenuItem()
        btnSubmitData = New Button()
        Label1 = New Label()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' EleEndDate
        ' 
        EleEndDate.Anchor = AnchorStyles.Top
        EleEndDate.Format = DateTimePickerFormat.Short
        EleEndDate.Location = New Point(48, 183)
        EleEndDate.Name = "EleEndDate"
        EleEndDate.Size = New Size(105, 23)
        EleEndDate.TabIndex = 23
        ' 
        ' EleStartDate
        ' 
        EleStartDate.Anchor = AnchorStyles.Top
        EleStartDate.Format = DateTimePickerFormat.Short
        EleStartDate.Location = New Point(48, 152)
        EleStartDate.Name = "EleStartDate"
        EleStartDate.Size = New Size(105, 23)
        EleStartDate.TabIndex = 22
        ' 
        ' txtEleCost
        ' 
        txtEleCost.Anchor = AnchorStyles.Top
        txtEleCost.Location = New Point(297, 272)
        txtEleCost.Name = "txtEleCost"
        txtEleCost.ReadOnly = True
        txtEleCost.Size = New Size(162, 23)
        txtEleCost.TabIndex = 55
        ' 
        ' Label70
        ' 
        Label70.Anchor = AnchorStyles.Top
        Label70.AutoSize = True
        Label70.Location = New Point(159, 272)
        Label70.Name = "Label70"
        Label70.Size = New Size(51, 17)
        Label70.TabIndex = 54
        Label70.Text = "EleCost"
        ' 
        ' txtEleUnitePrice
        ' 
        txtEleUnitePrice.Anchor = AnchorStyles.Top
        txtEleUnitePrice.Location = New Point(297, 243)
        txtEleUnitePrice.Name = "txtEleUnitePrice"
        txtEleUnitePrice.Size = New Size(162, 23)
        txtEleUnitePrice.TabIndex = 53
        txtEleUnitePrice.Text = "1.2"
        ' 
        ' Label71
        ' 
        Label71.Anchor = AnchorStyles.Top
        Label71.AutoSize = True
        Label71.Location = New Point(159, 243)
        Label71.Name = "Label71"
        Label71.Size = New Size(76, 17)
        Label71.TabIndex = 52
        Label71.Text = "EleUnitPrice"
        ' 
        ' txtEleUsed
        ' 
        txtEleUsed.Anchor = AnchorStyles.Top
        txtEleUsed.Location = New Point(297, 213)
        txtEleUsed.Name = "txtEleUsed"
        txtEleUsed.ReadOnly = True
        txtEleUsed.Size = New Size(162, 23)
        txtEleUsed.TabIndex = 51
        ' 
        ' Label72
        ' 
        Label72.Anchor = AnchorStyles.Top
        Label72.AutoSize = True
        Label72.Location = New Point(159, 213)
        Label72.Name = "Label72"
        Label72.Size = New Size(55, 17)
        Label72.TabIndex = 50
        Label72.Text = "EleUsed"
        ' 
        ' txtEleEndValue
        ' 
        txtEleEndValue.Anchor = AnchorStyles.Top
        txtEleEndValue.Location = New Point(297, 184)
        txtEleEndValue.Name = "txtEleEndValue"
        txtEleEndValue.Size = New Size(162, 23)
        txtEleEndValue.TabIndex = 5
        txtEleEndValue.Text = "200"
        ' 
        ' Label73
        ' 
        Label73.Anchor = AnchorStyles.Top
        Label73.AutoSize = True
        Label73.Location = New Point(159, 184)
        Label73.Name = "Label73"
        Label73.Size = New Size(79, 17)
        Label73.TabIndex = 48
        Label73.Text = "EleEndValue"
        ' 
        ' txtEleStartValue
        ' 
        txtEleStartValue.Anchor = AnchorStyles.Top
        txtEleStartValue.Location = New Point(297, 154)
        txtEleStartValue.Name = "txtEleStartValue"
        txtEleStartValue.Size = New Size(162, 23)
        txtEleStartValue.TabIndex = 4
        txtEleStartValue.Text = "100"
        ' 
        ' Label74
        ' 
        Label74.Anchor = AnchorStyles.Top
        Label74.AutoSize = True
        Label74.Location = New Point(159, 154)
        Label74.Name = "Label74"
        Label74.Size = New Size(84, 17)
        Label74.TabIndex = 46
        Label74.Text = "EleStartValue"
        ' 
        ' txtOthers
        ' 
        txtOthers.Anchor = AnchorStyles.Top
        txtOthers.Location = New Point(297, 117)
        txtOthers.Name = "txtOthers"
        txtOthers.Size = New Size(162, 23)
        txtOthers.TabIndex = 3
        txtOthers.Text = "0"
        ' 
        ' Label75
        ' 
        Label75.Anchor = AnchorStyles.Top
        Label75.AutoSize = True
        Label75.Location = New Point(159, 117)
        Label75.Name = "Label75"
        Label75.Size = New Size(47, 17)
        Label75.TabIndex = 44
        Label75.Text = "Others"
        ' 
        ' HouseCostEndDate
        ' 
        HouseCostEndDate.Anchor = AnchorStyles.Top
        HouseCostEndDate.Format = DateTimePickerFormat.Short
        HouseCostEndDate.Location = New Point(48, 87)
        HouseCostEndDate.Name = "HouseCostEndDate"
        HouseCostEndDate.Size = New Size(105, 23)
        HouseCostEndDate.TabIndex = 21
        ' 
        ' HouseCostStartDate
        ' 
        HouseCostStartDate.Anchor = AnchorStyles.Top
        HouseCostStartDate.Format = DateTimePickerFormat.Short
        HouseCostStartDate.Location = New Point(48, 59)
        HouseCostStartDate.Name = "HouseCostStartDate"
        HouseCostStartDate.Size = New Size(105, 23)
        HouseCostStartDate.TabIndex = 20
        ' 
        ' txtHouseCost
        ' 
        txtHouseCost.Anchor = AnchorStyles.Top
        txtHouseCost.Location = New Point(297, 77)
        txtHouseCost.Name = "txtHouseCost"
        txtHouseCost.Size = New Size(162, 23)
        txtHouseCost.TabIndex = 2
        txtHouseCost.Text = "500"
        ' 
        ' Label76
        ' 
        Label76.Anchor = AnchorStyles.Top
        Label76.AutoSize = True
        Label76.Location = New Point(159, 77)
        Label76.Name = "Label76"
        Label76.Size = New Size(71, 17)
        Label76.TabIndex = 40
        Label76.Text = "HouseCost"
        ' 
        ' SubWaterEndDate
        ' 
        SubWaterEndDate.Anchor = AnchorStyles.Top
        SubWaterEndDate.Format = DateTimePickerFormat.Short
        SubWaterEndDate.Location = New Point(48, 689)
        SubWaterEndDate.Name = "SubWaterEndDate"
        SubWaterEndDate.Size = New Size(105, 23)
        SubWaterEndDate.TabIndex = 29
        ' 
        ' SubWaterStartDate
        ' 
        SubWaterStartDate.Anchor = AnchorStyles.Top
        SubWaterStartDate.Format = DateTimePickerFormat.Short
        SubWaterStartDate.Location = New Point(48, 658)
        SubWaterStartDate.Name = "SubWaterStartDate"
        SubWaterStartDate.Size = New Size(105, 23)
        SubWaterStartDate.TabIndex = 28
        ' 
        ' txtSubWaterUsed
        ' 
        txtSubWaterUsed.Anchor = AnchorStyles.Top
        txtSubWaterUsed.Location = New Point(297, 722)
        txtSubWaterUsed.Name = "txtSubWaterUsed"
        txtSubWaterUsed.ReadOnly = True
        txtSubWaterUsed.Size = New Size(162, 23)
        txtSubWaterUsed.TabIndex = 87
        ' 
        ' Label77
        ' 
        Label77.Anchor = AnchorStyles.Top
        Label77.AutoSize = True
        Label77.Location = New Point(161, 722)
        Label77.Name = "Label77"
        Label77.Size = New Size(95, 17)
        Label77.TabIndex = 86
        Label77.Text = "SubWaterUsed"
        ' 
        ' txtSubWaterEndValue
        ' 
        txtSubWaterEndValue.Anchor = AnchorStyles.Top
        txtSubWaterEndValue.Location = New Point(297, 693)
        txtSubWaterEndValue.Name = "txtSubWaterEndValue"
        txtSubWaterEndValue.Size = New Size(162, 23)
        txtSubWaterEndValue.TabIndex = 11
        txtSubWaterEndValue.Text = "200"
        ' 
        ' Label78
        ' 
        Label78.Anchor = AnchorStyles.Top
        Label78.AutoSize = True
        Label78.Location = New Point(161, 693)
        Label78.Name = "Label78"
        Label78.Size = New Size(119, 17)
        Label78.TabIndex = 84
        Label78.Text = "SubWaterEndValue"
        ' 
        ' txtSubWaterStartValue
        ' 
        txtSubWaterStartValue.Anchor = AnchorStyles.Top
        txtSubWaterStartValue.Location = New Point(297, 663)
        txtSubWaterStartValue.Name = "txtSubWaterStartValue"
        txtSubWaterStartValue.Size = New Size(162, 23)
        txtSubWaterStartValue.TabIndex = 10
        txtSubWaterStartValue.Text = "100"
        ' 
        ' Label79
        ' 
        Label79.Anchor = AnchorStyles.Top
        Label79.AutoSize = True
        Label79.Location = New Point(161, 663)
        Label79.Name = "Label79"
        Label79.Size = New Size(124, 17)
        Label79.TabIndex = 82
        Label79.Text = "SubWaterStartValue"
        ' 
        ' WaterEndDate
        ' 
        WaterEndDate.Anchor = AnchorStyles.Top
        WaterEndDate.Format = DateTimePickerFormat.Short
        WaterEndDate.Location = New Point(48, 514)
        WaterEndDate.Name = "WaterEndDate"
        WaterEndDate.Size = New Size(105, 23)
        WaterEndDate.TabIndex = 27
        ' 
        ' WaterStartDate
        ' 
        WaterStartDate.Anchor = AnchorStyles.Top
        WaterStartDate.Format = DateTimePickerFormat.Short
        WaterStartDate.Location = New Point(48, 483)
        WaterStartDate.Name = "WaterStartDate"
        WaterStartDate.Size = New Size(105, 23)
        WaterStartDate.TabIndex = 26
        ' 
        ' SubEleEndDate
        ' 
        SubEleEndDate.Anchor = AnchorStyles.Top
        SubEleEndDate.Format = DateTimePickerFormat.Short
        SubEleEndDate.Location = New Point(48, 346)
        SubEleEndDate.Name = "SubEleEndDate"
        SubEleEndDate.Size = New Size(105, 23)
        SubEleEndDate.TabIndex = 25
        ' 
        ' SubEleStartDate
        ' 
        SubEleStartDate.Anchor = AnchorStyles.Top
        SubEleStartDate.Format = DateTimePickerFormat.Short
        SubEleStartDate.Location = New Point(48, 315)
        SubEleStartDate.Name = "SubEleStartDate"
        SubEleStartDate.Size = New Size(105, 23)
        SubEleStartDate.TabIndex = 24
        ' 
        ' txtWaterCost
        ' 
        txtWaterCost.Anchor = AnchorStyles.Top
        txtWaterCost.Location = New Point(297, 606)
        txtWaterCost.Name = "txtWaterCost"
        txtWaterCost.ReadOnly = True
        txtWaterCost.Size = New Size(162, 23)
        txtWaterCost.TabIndex = 77
        ' 
        ' lblWaterCost
        ' 
        lblWaterCost.Anchor = AnchorStyles.Top
        lblWaterCost.AutoSize = True
        lblWaterCost.Location = New Point(161, 606)
        lblWaterCost.Name = "lblWaterCost"
        lblWaterCost.Size = New Size(81, 17)
        lblWaterCost.TabIndex = 76
        lblWaterCost.Text = "WaterCost/2"
        ' 
        ' txtWaterUnitPrice
        ' 
        txtWaterUnitPrice.Anchor = AnchorStyles.Top
        txtWaterUnitPrice.Location = New Point(297, 577)
        txtWaterUnitPrice.Name = "txtWaterUnitPrice"
        txtWaterUnitPrice.Size = New Size(162, 23)
        txtWaterUnitPrice.TabIndex = 75
        txtWaterUnitPrice.Text = "7"
        ' 
        ' Label81
        ' 
        Label81.Anchor = AnchorStyles.Top
        Label81.AutoSize = True
        Label81.Location = New Point(161, 577)
        Label81.Name = "Label81"
        Label81.Size = New Size(94, 17)
        Label81.TabIndex = 74
        Label81.Text = "WaterUnitPrice"
        ' 
        ' txtWaterUsed
        ' 
        txtWaterUsed.Anchor = AnchorStyles.Top
        txtWaterUsed.Location = New Point(297, 547)
        txtWaterUsed.Name = "txtWaterUsed"
        txtWaterUsed.ReadOnly = True
        txtWaterUsed.Size = New Size(162, 23)
        txtWaterUsed.TabIndex = 73
        ' 
        ' Label82
        ' 
        Label82.Anchor = AnchorStyles.Top
        Label82.AutoSize = True
        Label82.Location = New Point(161, 547)
        Label82.Name = "Label82"
        Label82.Size = New Size(73, 17)
        Label82.TabIndex = 72
        Label82.Text = "WaterUsed"
        ' 
        ' txtWaterEndValue
        ' 
        txtWaterEndValue.Anchor = AnchorStyles.Top
        txtWaterEndValue.Location = New Point(297, 518)
        txtWaterEndValue.Name = "txtWaterEndValue"
        txtWaterEndValue.Size = New Size(162, 23)
        txtWaterEndValue.TabIndex = 9
        txtWaterEndValue.Text = "200"
        ' 
        ' Label83
        ' 
        Label83.Anchor = AnchorStyles.Top
        Label83.AutoSize = True
        Label83.Location = New Point(161, 518)
        Label83.Name = "Label83"
        Label83.Size = New Size(97, 17)
        Label83.TabIndex = 70
        Label83.Text = "WaterEndValue"
        ' 
        ' txtWaterStartValue
        ' 
        txtWaterStartValue.Anchor = AnchorStyles.Top
        txtWaterStartValue.Location = New Point(297, 488)
        txtWaterStartValue.Name = "txtWaterStartValue"
        txtWaterStartValue.Size = New Size(162, 23)
        txtWaterStartValue.TabIndex = 8
        txtWaterStartValue.Text = "100"
        ' 
        ' Label84
        ' 
        Label84.Anchor = AnchorStyles.Top
        Label84.AutoSize = True
        Label84.Location = New Point(161, 488)
        Label84.Name = "Label84"
        Label84.Size = New Size(102, 17)
        Label84.TabIndex = 68
        Label84.Text = "WaterStartValue"
        ' 
        ' txtSubEleCost
        ' 
        txtSubEleCost.Anchor = AnchorStyles.Top
        txtSubEleCost.Location = New Point(297, 434)
        txtSubEleCost.Name = "txtSubEleCost"
        txtSubEleCost.ReadOnly = True
        txtSubEleCost.Size = New Size(162, 23)
        txtSubEleCost.TabIndex = 67
        ' 
        ' lblSubEleCost
        ' 
        lblSubEleCost.Anchor = AnchorStyles.Top
        lblSubEleCost.AutoSize = True
        lblSubEleCost.Location = New Point(161, 433)
        lblSubEleCost.Name = "lblSubEleCost"
        lblSubEleCost.Size = New Size(85, 17)
        lblSubEleCost.TabIndex = 66
        lblSubEleCost.Text = "SubEleCost/2"
        ' 
        ' txtSubEleUnitPrice
        ' 
        txtSubEleUnitPrice.Anchor = AnchorStyles.Top
        txtSubEleUnitPrice.Location = New Point(297, 405)
        txtSubEleUnitPrice.Name = "txtSubEleUnitPrice"
        txtSubEleUnitPrice.Size = New Size(162, 23)
        txtSubEleUnitPrice.TabIndex = 65
        txtSubEleUnitPrice.Text = "1.2"
        ' 
        ' Label86
        ' 
        Label86.Anchor = AnchorStyles.Top
        Label86.AutoSize = True
        Label86.Location = New Point(161, 403)
        Label86.Name = "Label86"
        Label86.Size = New Size(98, 17)
        Label86.TabIndex = 64
        Label86.Text = "SubEleUnitPrice"
        ' 
        ' txtSubEleUsed
        ' 
        txtSubEleUsed.Anchor = AnchorStyles.Top
        txtSubEleUsed.Location = New Point(297, 376)
        txtSubEleUsed.Name = "txtSubEleUsed"
        txtSubEleUsed.ReadOnly = True
        txtSubEleUsed.Size = New Size(162, 23)
        txtSubEleUsed.TabIndex = 63
        ' 
        ' Label87
        ' 
        Label87.Anchor = AnchorStyles.Top
        Label87.AutoSize = True
        Label87.Location = New Point(161, 374)
        Label87.Name = "Label87"
        Label87.Size = New Size(77, 17)
        Label87.TabIndex = 62
        Label87.Text = "SubEleUsed"
        ' 
        ' txtSubEleEndValue
        ' 
        txtSubEleEndValue.Anchor = AnchorStyles.Top
        txtSubEleEndValue.Location = New Point(297, 346)
        txtSubEleEndValue.Name = "txtSubEleEndValue"
        txtSubEleEndValue.Size = New Size(162, 23)
        txtSubEleEndValue.TabIndex = 7
        txtSubEleEndValue.Text = "200"
        ' 
        ' Label88
        ' 
        Label88.Anchor = AnchorStyles.Top
        Label88.AutoSize = True
        Label88.Location = New Point(161, 344)
        Label88.Name = "Label88"
        Label88.Size = New Size(101, 17)
        Label88.TabIndex = 60
        Label88.Text = "SubEleEndValue"
        ' 
        ' txtSubEleStartValue
        ' 
        txtSubEleStartValue.Anchor = AnchorStyles.Top
        txtSubEleStartValue.Location = New Point(297, 317)
        txtSubEleStartValue.Name = "txtSubEleStartValue"
        txtSubEleStartValue.Size = New Size(162, 23)
        txtSubEleStartValue.TabIndex = 6
        txtSubEleStartValue.Text = "100"
        ' 
        ' Label89
        ' 
        Label89.Anchor = AnchorStyles.Top
        Label89.AutoSize = True
        Label89.Location = New Point(161, 315)
        Label89.Name = "Label89"
        Label89.Size = New Size(106, 17)
        Label89.TabIndex = 58
        Label89.Text = "SubEleStartValue"
        ' 
        ' txtTotalCost
        ' 
        txtTotalCost.Anchor = AnchorStyles.Top
        txtTotalCost.Location = New Point(297, 841)
        txtTotalCost.Name = "txtTotalCost"
        txtTotalCost.ReadOnly = True
        txtTotalCost.Size = New Size(162, 23)
        txtTotalCost.TabIndex = 103
        ' 
        ' Label90
        ' 
        Label90.Anchor = AnchorStyles.Top
        Label90.AutoSize = True
        Label90.Location = New Point(164, 841)
        Label90.Name = "Label90"
        Label90.Size = New Size(94, 17)
        Label90.TabIndex = 102
        Label90.Text = "Click TotalCost"
        ' 
        ' txtSubWaterCost
        ' 
        txtSubWaterCost.Anchor = AnchorStyles.Top
        txtSubWaterCost.Location = New Point(297, 783)
        txtSubWaterCost.Name = "txtSubWaterCost"
        txtSubWaterCost.ReadOnly = True
        txtSubWaterCost.Size = New Size(162, 23)
        txtSubWaterCost.TabIndex = 99
        ' 
        ' lblSubWaterCost
        ' 
        lblSubWaterCost.Anchor = AnchorStyles.Top
        lblSubWaterCost.AutoSize = True
        lblSubWaterCost.Location = New Point(164, 783)
        lblSubWaterCost.Name = "lblSubWaterCost"
        lblSubWaterCost.Size = New Size(103, 17)
        lblSubWaterCost.TabIndex = 98
        lblSubWaterCost.Text = "SubWaterCost/2"
        ' 
        ' txtSubWaterUnitPrice
        ' 
        txtSubWaterUnitPrice.Anchor = AnchorStyles.Top
        txtSubWaterUnitPrice.Location = New Point(297, 754)
        txtSubWaterUnitPrice.Name = "txtSubWaterUnitPrice"
        txtSubWaterUnitPrice.Size = New Size(162, 23)
        txtSubWaterUnitPrice.TabIndex = 97
        txtSubWaterUnitPrice.Text = "7"
        ' 
        ' Label92
        ' 
        Label92.Anchor = AnchorStyles.Top
        Label92.AutoSize = True
        Label92.Location = New Point(164, 754)
        Label92.Name = "Label92"
        Label92.Size = New Size(116, 17)
        Label92.TabIndex = 96
        Label92.Text = "SubWaterUnitPrice"
        ' 
        ' txtRoomNumber
        ' 
        txtRoomNumber.Anchor = AnchorStyles.Top
        txtRoomNumber.FormattingEnabled = True
        txtRoomNumber.Items.AddRange(New Object() {"101RoomEast", "102RoomSouth", "103RoomWest"})
        txtRoomNumber.Location = New Point(297, 28)
        txtRoomNumber.Name = "txtRoomNumber"
        txtRoomNumber.Size = New Size(162, 25)
        txtRoomNumber.TabIndex = 1
        ' 
        ' Label96
        ' 
        Label96.Anchor = AnchorStyles.Top
        Label96.AutoSize = True
        Label96.Location = New Point(186, 31)
        Label96.Name = "Label96"
        Label96.Size = New Size(81, 17)
        Label96.TabIndex = 106
        Label96.Text = "Select Room"
        ' 
        ' btnSavedata
        ' 
        btnSavedata.Anchor = AnchorStyles.Top
        btnSavedata.Location = New Point(336, 890)
        btnSavedata.Name = "btnSavedata"
        btnSavedata.Size = New Size(88, 32)
        btnSavedata.TabIndex = 108
        btnSavedata.Text = "Save Data"
        btnSavedata.UseVisualStyleBackColor = True
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.Items.AddRange(New ToolStripItem() {FileToolStripMenuItem, ViewToolStripMenuItem, EditToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(549, 25)
        MenuStrip1.TabIndex = 109
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' FileToolStripMenuItem
        ' 
        FileToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {SaveDataToolStripMenuItem, ExitToolStripMenuItem})
        FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        FileToolStripMenuItem.Size = New Size(39, 21)
        FileToolStripMenuItem.Text = "File"
        ' 
        ' SaveDataToolStripMenuItem
        ' 
        SaveDataToolStripMenuItem.Name = "SaveDataToolStripMenuItem"
        SaveDataToolStripMenuItem.Size = New Size(134, 22)
        SaveDataToolStripMenuItem.Text = "Save Data"
        ' 
        ' ExitToolStripMenuItem
        ' 
        ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        ExitToolStripMenuItem.Size = New Size(134, 22)
        ExitToolStripMenuItem.Text = "Exit"
        ' 
        ' ViewToolStripMenuItem
        ' 
        ViewToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {ViewRecordToolStripMenuItem})
        ViewToolStripMenuItem.Name = "ViewToolStripMenuItem"
        ViewToolStripMenuItem.Size = New Size(47, 21)
        ViewToolStripMenuItem.Text = "View"
        ' 
        ' ViewRecordToolStripMenuItem
        ' 
        ViewRecordToolStripMenuItem.Name = "ViewRecordToolStripMenuItem"
        ViewRecordToolStripMenuItem.Size = New Size(149, 22)
        ViewRecordToolStripMenuItem.Text = "View Record"
        ' 
        ' EditToolStripMenuItem
        ' 
        EditToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {EditRoomUserToolStripMenuItem, ChangeUnitPriceToolStripMenuItem, ChangePasswordToolStripMenuItem1})
        EditToolStripMenuItem.Name = "EditToolStripMenuItem"
        EditToolStripMenuItem.Size = New Size(42, 21)
        EditToolStripMenuItem.Text = "Edit"
        ' 
        ' EditRoomUserToolStripMenuItem
        ' 
        EditRoomUserToolStripMenuItem.Name = "EditRoomUserToolStripMenuItem"
        EditRoomUserToolStripMenuItem.Size = New Size(180, 22)
        EditRoomUserToolStripMenuItem.Text = "Edit RoomUser"
        ' 
        ' ChangeUnitPriceToolStripMenuItem
        ' 
        ChangeUnitPriceToolStripMenuItem.Name = "ChangeUnitPriceToolStripMenuItem"
        ChangeUnitPriceToolStripMenuItem.Size = New Size(180, 22)
        ChangeUnitPriceToolStripMenuItem.Text = "Change UnitPrice"
        ' 
        ' ChangePasswordToolStripMenuItem1
        ' 
        ChangePasswordToolStripMenuItem1.Name = "ChangePasswordToolStripMenuItem1"
        ChangePasswordToolStripMenuItem1.Size = New Size(180, 22)
        ChangePasswordToolStripMenuItem1.Text = "Change Password"
        ' 
        ' btnSubmitData
        ' 
        btnSubmitData.Anchor = AnchorStyles.Top
        btnSubmitData.Location = New Point(198, 890)
        btnSubmitData.Name = "btnSubmitData"
        btnSubmitData.Size = New Size(88, 32)
        btnSubmitData.TabIndex = 110
        btnSubmitData.Text = "Submit Data"
        btnSubmitData.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Microsoft YaHei UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(288, 888)
        Label1.Name = "Label1"
        Label1.Size = New Size(46, 39)
        Label1.TabIndex = 111
        Label1.Text = "→"
        ' 
        ' FormCalculate
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 17.0F)
        AutoScaleMode = AutoScaleMode.Font
        AutoScroll = True
        ClientSize = New Size(549, 961)
        Controls.Add(Label1)
        Controls.Add(btnSubmitData)
        Controls.Add(btnSavedata)
        Controls.Add(Label96)
        Controls.Add(txtRoomNumber)
        Controls.Add(txtTotalCost)
        Controls.Add(Label90)
        Controls.Add(txtSubWaterCost)
        Controls.Add(lblSubWaterCost)
        Controls.Add(txtSubWaterUnitPrice)
        Controls.Add(Label92)
        Controls.Add(SubWaterEndDate)
        Controls.Add(SubWaterStartDate)
        Controls.Add(txtSubWaterUsed)
        Controls.Add(Label77)
        Controls.Add(txtSubWaterEndValue)
        Controls.Add(Label78)
        Controls.Add(txtSubWaterStartValue)
        Controls.Add(Label79)
        Controls.Add(WaterEndDate)
        Controls.Add(WaterStartDate)
        Controls.Add(SubEleEndDate)
        Controls.Add(SubEleStartDate)
        Controls.Add(txtWaterCost)
        Controls.Add(lblWaterCost)
        Controls.Add(txtWaterUnitPrice)
        Controls.Add(Label81)
        Controls.Add(txtWaterUsed)
        Controls.Add(Label82)
        Controls.Add(txtWaterEndValue)
        Controls.Add(Label83)
        Controls.Add(txtWaterStartValue)
        Controls.Add(Label84)
        Controls.Add(txtSubEleCost)
        Controls.Add(lblSubEleCost)
        Controls.Add(txtSubEleUnitPrice)
        Controls.Add(Label86)
        Controls.Add(txtSubEleUsed)
        Controls.Add(Label87)
        Controls.Add(txtSubEleEndValue)
        Controls.Add(Label88)
        Controls.Add(txtSubEleStartValue)
        Controls.Add(Label89)
        Controls.Add(EleEndDate)
        Controls.Add(EleStartDate)
        Controls.Add(txtEleCost)
        Controls.Add(Label70)
        Controls.Add(txtEleUnitePrice)
        Controls.Add(Label71)
        Controls.Add(txtEleUsed)
        Controls.Add(Label72)
        Controls.Add(txtEleEndValue)
        Controls.Add(Label73)
        Controls.Add(txtEleStartValue)
        Controls.Add(Label74)
        Controls.Add(txtOthers)
        Controls.Add(Label75)
        Controls.Add(HouseCostEndDate)
        Controls.Add(HouseCostStartDate)
        Controls.Add(txtHouseCost)
        Controls.Add(Label76)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "FormCalculate"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Calculate"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents EleEndDate As DateTimePicker
    Friend WithEvents EleStartDate As DateTimePicker
    Friend WithEvents txtEleCost As TextBox
    Friend WithEvents Label70 As Label
    Friend WithEvents txtEleUnitePrice As TextBox
    Friend WithEvents Label71 As Label
    Friend WithEvents txtEleUsed As TextBox
    Friend WithEvents Label72 As Label
    Friend WithEvents txtEleEndValue As TextBox
    Friend WithEvents Label73 As Label
    Friend WithEvents txtEleStartValue As TextBox
    Friend WithEvents Label74 As Label
    Friend WithEvents txtOthers As TextBox
    Friend WithEvents Label75 As Label
    Friend WithEvents HouseCostEndDate As DateTimePicker
    Friend WithEvents HouseCostStartDate As DateTimePicker
    Friend WithEvents txtHouseCost As TextBox
    Friend WithEvents Label76 As Label
    Friend WithEvents SubWaterEndDate As DateTimePicker
    Friend WithEvents SubWaterStartDate As DateTimePicker
    Friend WithEvents txtSubWaterUsed As TextBox
    Friend WithEvents Label77 As Label
    Friend WithEvents txtSubWaterEndValue As TextBox
    Friend WithEvents Label78 As Label
    Friend WithEvents txtSubWaterStartValue As TextBox
    Friend WithEvents Label79 As Label
    Friend WithEvents WaterEndDate As DateTimePicker
    Friend WithEvents WaterStartDate As DateTimePicker
    Friend WithEvents SubEleEndDate As DateTimePicker
    Friend WithEvents SubEleStartDate As DateTimePicker
    Friend WithEvents txtWaterCost As TextBox
    Friend WithEvents lblWaterCost As Label
    Friend WithEvents txtWaterUnitPrice As TextBox
    Friend WithEvents Label81 As Label
    Friend WithEvents txtWaterUsed As TextBox
    Friend WithEvents Label82 As Label
    Friend WithEvents txtWaterEndValue As TextBox
    Friend WithEvents Label83 As Label
    Friend WithEvents txtWaterStartValue As TextBox
    Friend WithEvents Label84 As Label
    Friend WithEvents txtSubEleCost As TextBox
    Friend WithEvents lblSubEleCost As Label
    Friend WithEvents txtSubEleUnitPrice As TextBox
    Friend WithEvents Label86 As Label
    Friend WithEvents txtSubEleUsed As TextBox
    Friend WithEvents Label87 As Label
    Friend WithEvents txtSubEleEndValue As TextBox
    Friend WithEvents Label88 As Label
    Friend WithEvents txtSubEleStartValue As TextBox
    Friend WithEvents Label89 As Label
    Friend WithEvents txtTotalCost As TextBox
    Friend WithEvents Label90 As Label
    Friend WithEvents txtSubWaterCost As TextBox
    Friend WithEvents lblSubWaterCost As Label
    Friend WithEvents txtSubWaterUnitPrice As TextBox
    Friend WithEvents Label92 As Label
    Friend WithEvents txtRoomNumber As ComboBox
    Friend WithEvents Label96 As Label
    Friend WithEvents btnSavedata As Button
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SaveDataToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EditToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EditRoomUserToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ChangeUnitPriceToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ChangePasswordToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents ViewToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ViewRecordToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents btnSubmitData As Button
    Friend WithEvents Label1 As Label
End Class
