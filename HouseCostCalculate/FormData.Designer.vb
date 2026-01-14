<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormData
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
        TXTEndDate = New DateTimePicker()
        TXTStartDate = New DateTimePicker()
        TXTRoomNumber = New ComboBox()
        TextBox4 = New TextBox()
        ButtonQuery = New Button()
        DataGridView1 = New DataGridView()
        Column1 = New DataGridViewTextBoxColumn()
        房间号 = New DataGridViewTextBoxColumn()
        开始日期 = New DataGridViewTextBoxColumn()
        Column2 = New DataGridViewTextBoxColumn()
        Column3 = New DataGridViewTextBoxColumn()
        Column4 = New DataGridViewTextBoxColumn()
        Column5 = New DataGridViewTextBoxColumn()
        Column6 = New DataGridViewTextBoxColumn()
        Column7 = New DataGridViewTextBoxColumn()
        Column8 = New DataGridViewTextBoxColumn()
        Column9 = New DataGridViewTextBoxColumn()
        Column10 = New DataGridViewTextBoxColumn()
        Column11 = New DataGridViewTextBoxColumn()
        Column12 = New DataGridViewTextBoxColumn()
        Column13 = New DataGridViewTextBoxColumn()
        Column14 = New DataGridViewTextBoxColumn()
        Column15 = New DataGridViewTextBoxColumn()
        Column16 = New DataGridViewTextBoxColumn()
        Column17 = New DataGridViewTextBoxColumn()
        Column18 = New DataGridViewTextBoxColumn()
        Column19 = New DataGridViewTextBoxColumn()
        Column20 = New DataGridViewTextBoxColumn()
        Column21 = New DataGridViewTextBoxColumn()
        Column22 = New DataGridViewTextBoxColumn()
        Column23 = New DataGridViewTextBoxColumn()
        Column24 = New DataGridViewTextBoxColumn()
        Column25 = New DataGridViewTextBoxColumn()
        Column26 = New DataGridViewTextBoxColumn()
        Column27 = New DataGridViewTextBoxColumn()
        Column28 = New DataGridViewTextBoxColumn()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' TXTEndDate
        ' 
        TXTEndDate.Location = New Point(294, 12)
        TXTEndDate.Name = "TXTEndDate"
        TXTEndDate.Size = New Size(134, 23)
        TXTEndDate.TabIndex = 6
        TXTEndDate.Value = New Date(2023, 9, 3, 0, 0, 0, 0)
        ' 
        ' TXTStartDate
        ' 
        TXTStartDate.Location = New Point(150, 13)
        TXTStartDate.Name = "TXTStartDate"
        TXTStartDate.Size = New Size(120, 23)
        TXTStartDate.TabIndex = 5
        TXTStartDate.Value = New Date(2023, 9, 3, 0, 0, 0, 0)
        ' 
        ' TXTRoomNumber
        ' 
        TXTRoomNumber.FormattingEnabled = True
        TXTRoomNumber.Items.AddRange(New Object() {"01东面", "02南面", "03阳台"})
        TXTRoomNumber.Location = New Point(23, 12)
        TXTRoomNumber.Name = "TXTRoomNumber"
        TXTRoomNumber.Size = New Size(121, 25)
        TXTRoomNumber.TabIndex = 4
        TXTRoomNumber.Text = "01东面"
        ' 
        ' TextBox4
        ' 
        TextBox4.Enabled = False
        TextBox4.Location = New Point(274, 12)
        TextBox4.Name = "TextBox4"
        TextBox4.Size = New Size(17, 23)
        TextBox4.TabIndex = 7
        TextBox4.Text = "到"
        ' 
        ' ButtonQuery
        ' 
        ButtonQuery.Location = New Point(434, 12)
        ButtonQuery.Name = "ButtonQuery"
        ButtonQuery.Size = New Size(75, 23)
        ButtonQuery.TabIndex = 8
        ButtonQuery.Text = "查询"
        ButtonQuery.UseVisualStyleBackColor = True
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToOrderColumns = True
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {Column1, 房间号, 开始日期, Column2, Column3, Column4, Column5, Column6, Column7, Column8, Column9, Column10, Column11, Column12, Column13, Column14, Column15, Column16, Column17, Column18, Column19, Column20, Column21, Column22, Column23, Column24, Column25, Column26, Column27, Column28})
        DataGridView1.Location = New Point(0, 72)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.Size = New Size(907, 380)
        DataGridView1.TabIndex = 9
        ' 
        ' Column1
        ' 
        Column1.HeaderText = "日期时间"
        Column1.Name = "Column1"
        ' 
        ' 房间号
        ' 
        房间号.HeaderText = "房间号"
        房间号.Name = "房间号"
        ' 
        ' 开始日期
        ' 
        开始日期.HeaderText = "开始日期"
        开始日期.Name = "开始日期"
        ' 
        ' Column2
        ' 
        Column2.HeaderText = "截止日期"
        Column2.Name = "Column2"
        ' 
        ' Column3
        ' 
        Column3.HeaderText = "房租"
        Column3.Name = "Column3"
        ' 
        ' Column4
        ' 
        Column4.HeaderText = "电费单价"
        Column4.Name = "Column4"
        ' 
        ' Column5
        ' 
        Column5.HeaderText = "月份A"
        Column5.Name = "Column5"
        ' 
        ' Column6
        ' 
        Column6.HeaderText = "月份B"
        Column6.Name = "Column6"
        ' 
        ' Column7
        ' 
        Column7.HeaderText = "月份A读数"
        Column7.Name = "Column7"
        ' 
        ' Column8
        ' 
        Column8.HeaderText = "月份B读数"
        Column8.Name = "Column8"
        ' 
        ' Column9
        ' 
        Column9.HeaderText = "用电"
        Column9.Name = "Column9"
        ' 
        ' Column10
        ' 
        Column10.HeaderText = "电费"
        Column10.Name = "Column10"
        ' 
        ' Column11
        ' 
        Column11.HeaderText = "小屋电费"
        Column11.Name = "Column11"
        ' 
        ' Column12
        ' 
        Column12.HeaderText = "水费单价"
        Column12.Name = "Column12"
        ' 
        ' Column13
        ' 
        Column13.HeaderText = "月份A"
        Column13.Name = "Column13"
        ' 
        ' Column14
        ' 
        Column14.HeaderText = "月份B"
        Column14.Name = "Column14"
        ' 
        ' Column15
        ' 
        Column15.HeaderText = "月份A读数"
        Column15.Name = "Column15"
        ' 
        ' Column16
        ' 
        Column16.HeaderText = "月份B读数"
        Column16.Name = "Column16"
        ' 
        ' Column17
        ' 
        Column17.HeaderText = "用水"
        Column17.Name = "Column17"
        ' 
        ' Column18
        ' 
        Column18.HeaderText = "水费"
        Column18.Name = "Column18"
        ' 
        ' Column19
        ' 
        Column19.HeaderText = "水费单价"
        Column19.Name = "Column19"
        ' 
        ' Column20
        ' 
        Column20.HeaderText = "小屋月份A"
        Column20.Name = "Column20"
        ' 
        ' Column21
        ' 
        Column21.HeaderText = "小屋月份B"
        Column21.Name = "Column21"
        ' 
        ' Column22
        ' 
        Column22.HeaderText = "小屋月份A读数"
        Column22.Name = "Column22"
        ' 
        ' Column23
        ' 
        Column23.HeaderText = "小屋月份B读数"
        Column23.Name = "Column23"
        ' 
        ' Column24
        ' 
        Column24.HeaderText = "小屋用水"
        Column24.Name = "Column24"
        ' 
        ' Column25
        ' 
        Column25.HeaderText = "小屋水费"
        Column25.Name = "Column25"
        ' 
        ' Column26
        ' 
        Column26.HeaderText = "其他项目"
        Column26.Name = "Column26"
        ' 
        ' Column27
        ' 
        Column27.HeaderText = "其他项目费用"
        Column27.Name = "Column27"
        ' 
        ' Column28
        ' 
        Column28.HeaderText = "总计"
        Column28.Name = "Column28"
        ' 
        ' FormData
        ' 
        AutoScaleDimensions = New SizeF(7F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(919, 464)
        Controls.Add(DataGridView1)
        Controls.Add(ButtonQuery)
        Controls.Add(TextBox4)
        Controls.Add(TXTEndDate)
        Controls.Add(TXTStartDate)
        Controls.Add(TXTRoomNumber)
        Name = "FormData"
        Text = "FormData"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents TXTEndDate As DateTimePicker
    Friend WithEvents TXTStartDate As DateTimePicker
    Friend WithEvents TXTRoomNumber As ComboBox
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents ButtonQuery As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents 房间号 As DataGridViewTextBoxColumn
    Friend WithEvents 开始日期 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents Column6 As DataGridViewTextBoxColumn
    Friend WithEvents Column7 As DataGridViewTextBoxColumn
    Friend WithEvents Column8 As DataGridViewTextBoxColumn
    Friend WithEvents Column9 As DataGridViewTextBoxColumn
    Friend WithEvents Column10 As DataGridViewTextBoxColumn
    Friend WithEvents Column11 As DataGridViewTextBoxColumn
    Friend WithEvents Column12 As DataGridViewTextBoxColumn
    Friend WithEvents Column13 As DataGridViewTextBoxColumn
    Friend WithEvents Column14 As DataGridViewTextBoxColumn
    Friend WithEvents Column15 As DataGridViewTextBoxColumn
    Friend WithEvents Column16 As DataGridViewTextBoxColumn
    Friend WithEvents Column17 As DataGridViewTextBoxColumn
    Friend WithEvents Column18 As DataGridViewTextBoxColumn
    Friend WithEvents Column19 As DataGridViewTextBoxColumn
    Friend WithEvents Column20 As DataGridViewTextBoxColumn
    Friend WithEvents Column21 As DataGridViewTextBoxColumn
    Friend WithEvents Column22 As DataGridViewTextBoxColumn
    Friend WithEvents Column23 As DataGridViewTextBoxColumn
    Friend WithEvents Column24 As DataGridViewTextBoxColumn
    Friend WithEvents Column25 As DataGridViewTextBoxColumn
    Friend WithEvents Column26 As DataGridViewTextBoxColumn
    Friend WithEvents Column27 As DataGridViewTextBoxColumn
    Friend WithEvents Column28 As DataGridViewTextBoxColumn
End Class
