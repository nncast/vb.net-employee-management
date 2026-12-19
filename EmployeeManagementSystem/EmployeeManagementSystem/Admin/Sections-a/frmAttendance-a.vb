Public Class frmAttendance
    Public attid As Integer = Nothing

    Private Sub frmAttendance_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()
        fill()
    End Sub

    Public Sub fill()
        Dim search As String = txtsearch.Text.Trim()
        Dim query As String = "SELECT a.id, a.employeeid, CONCAT(e.firstname, ' ', e.lastname) AS fullname, " & _
                             "a.date, a.status, a.timein, a.timeout " & _
                             "FROM tblattendance a " & _
                             "LEFT JOIN tblemployee e ON a.employeeid = e.id"

        If search <> "" Then
            query &= " WHERE (e.firstname LIKE @s OR e.lastname LIKE @s OR a.date LIKE @s OR a.status LIKE @s OR a.timein LIKE @s OR a.timeout LIKE @s)"
        End If

        query &= " ORDER BY ABS(DATEDIFF(CURDATE(), a.date)), a.date DESC"

        GetQuery(query, "att", P("@s", "%" & search & "%"))
        lvattendance.Items.Clear()

        For Each row As DataRow In ds.Tables("att").Rows
            Dim item As ListViewItem = lvattendance.Items.Add(row("id").ToString())
            item.SubItems.Add(row("employeeid").ToString())
            item.SubItems.Add(row("fullname").ToString())
            item.SubItems.Add(CDate(row("date")).ToShortDateString())
            item.SubItems.Add(row("status").ToString())
            item.SubItems.Add(If(IsDBNull(row("timein")), "00:00:00", row("timein").ToString()))
            item.SubItems.Add(If(IsDBNull(row("timeout")), "00:00:00", row("timeout").ToString()))

            Select Case row("status").ToString()
                Case "Present"
                    item.ForeColor = Color.FromArgb(26, 127, 55)
                Case "Late"
                    item.ForeColor = Color.FromArgb(180, 83, 9)
                Case "Absent"
                    item.ForeColor = Color.FromArgb(185, 28, 28)
                Case "On Leave"
                    item.ForeColor = Color.Blue
                Case Else
                    item.ForeColor = Color.FromArgb(27, 3, 29)
            End Select
        Next
    End Sub

    ' New, Update and the list's double-click all go through the same dialog:
    ' it takes the record id -- 0 to add -- and answers with its DialogResult.
    Private Sub OpenAttendance(recordId As Integer)
        Using dlg As New DlgAttendance()
            dlg.RecordID = recordId
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                fill()
                attid = Nothing
            End If
        End Using
    End Sub

    Private Sub btnnew_Click(sender As Object, e As EventArgs) Handles btnnew.Click
        OpenAttendance(0)
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If attid = Nothing Then
            MsgBox("Select an attendance record to update.", MsgBoxStyle.Information)
            Exit Sub
        End If
        OpenAttendance(attid)
    End Sub

    Private Sub lvattendance_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvattendance.SelectedIndexChanged
        If lvattendance.SelectedItems.Count = 0 Then
            attid = Nothing
            Exit Sub
        End If
        attid = CInt(lvattendance.SelectedItems(0).SubItems(0).Text)
    End Sub

    Private Sub lvattendance_DoubleClick(sender As Object, e As EventArgs) Handles lvattendance.DoubleClick
        If lvattendance.SelectedItems.Count = 0 Then Exit Sub
        OpenAttendance(CInt(lvattendance.SelectedItems(0).SubItems(0).Text))
    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        If attid = Nothing Then
            MsgBox("Select a record to delete.", MsgBoxStyle.Information)
            Exit Sub
        End If

        If MsgBox("Are you sure you want to delete this attendance record?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.Yes Then
            Try
                RecordsLogic.DeleteAttendance(attid)
            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
                Exit Sub
            End Try

            attid = Nothing
            fill()
            Toast.Notify("Attendance record deleted.")
        End If
    End Sub

    Private Sub txtsearch_TextChanged(sender As Object, e As EventArgs) Handles txtsearch.TextChanged
        fill()
    End Sub

    ' Window resizing. Holds the window to the size this layout was drawn
    ' for, and keeps the drawn panels in step with the anchored ones.
    Private Sub ResponsiveLoad(sender As Object, e As EventArgs) Handles MyBase.Load
        Responsive.Hold(Me)
        Ui.TrackButtons(Me)
        Responsive.Fill(Me.lvattendance)
        Responsive.Follow(Me.RectangleShape3, Responsive.Follows.Width Or Responsive.Follows.Height)
    End Sub
End Class
