Imports Data.RoomUserData
Imports Logic.RoomUserLogic

Public Class FormRoomUser
    Private Sub FormRoomUser_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            GetRoomUserLogic()
            dgvRoomUser.DataSource = RoomUserTable
            dgvRoomUser.Columns("ID").ReadOnly = True
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Room User fail", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub SaveDataToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveDataToolStripMenuItem.Click
        Try
            ChangeRoomUserLogic()
            MessageBox.Show("Room user data saved successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Save Room User data fail: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class