Public Class frmLeave_e
    Private selectedRequestId As Integer = -1

    Private Sub frmLeave_e_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()
        fill()
    End Sub

    Public Sub fill()
        Dim search As String = txtsearch.Text.Trim()
        Dim query As String = "SELECT * FROM tblleaverequests WHERE employeeid = @e"

        If search <> "" Then
            query &= " AND (reason LIKE @s OR status LIKE @s OR datefrom LIKE @s OR dateto LIKE @s)"
        End If

        query &= " ORDER BY datefrom ASC"

        GetQuery(query, "leaverequests", P("@e", loggedinemployeeid), P("@s", "%" & search & "%"))
        lvleavereq.Items.Clear()

        For Each row As DataRow In ds.Tables("leaverequests").Rows
            Dim item As New ListViewItem(row("id").ToString())
            item.SubItems.Add(Convert.ToDateTime(row("datefrom")).ToString("yyyy-MM-dd"))
            item.SubItems.Add(Convert.ToDateTime(row("dateto")).ToString("yyyy-MM-dd"))
            item.SubItems.Add(row("reason").ToString())
            item.SubItems.Add(row("status").ToString())

            Select Case row("status").ToString()
                Case "Pending"
                    item.ForeColor = Color.FromArgb(180, 83, 9)
                Case "Approved"
                    item.ForeColor = Color.FromArgb(26, 127, 55)
                Case "Rejected"
                    item.ForeColor = Color.FromArgb(185, 28, 28)
                Case Else
                    item.ForeColor = Color.FromArgb(27, 3, 29)
            End Select

            lvleavereq.Items.Add(item)
        Next
    End Sub

    ' New, Update and the list's double-click all go through the same dialog:
    ' it takes the request id -- 0 to file a new one -- and answers with its
    ' DialogResult.
    Private Sub OpenRequest(recordId As Integer)
        Using dlg As New DlgLeaveRequest()
            dlg.RecordID = recordId
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                fill()
                selectedRequestId = -1
            End If
        End Using
    End Sub

    Private Sub btnnew_Click(sender As Object, e As EventArgs) Handles btnnew.Click
        OpenRequest(0)
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If selectedRequestId = -1 Then
            MsgBox("Select a pending leave request first. Reviewed requests can't be changed.", MsgBoxStyle.Information, "No Request Selected")
            Exit Sub
        End If
        OpenRequest(selectedRequestId)
    End Sub

    ' Only a pending request counts as picked: a reviewed one is view-only, so
    ' Update and Delete have nothing to work on.
    Private Sub lvleavereq_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvleavereq.SelectedIndexChanged
        If lvleavereq.SelectedItems.Count = 0 Then
            selectedRequestId = -1
            Exit Sub
        End If

        Dim item As ListViewItem = lvleavereq.SelectedItems(0)
        If item.SubItems(4).Text = "Pending" Then
            selectedRequestId = CInt(item.SubItems(0).Text)
        Else
            selectedRequestId = -1
        End If
    End Sub

    Private Sub lvleavereq_DoubleClick(sender As Object, e As EventArgs) Handles lvleavereq.DoubleClick
        If lvleavereq.SelectedItems.Count = 0 Then Exit Sub

        Dim item As ListViewItem = lvleavereq.SelectedItems(0)
        If item.SubItems(4).Text <> "Pending" Then
            MsgBox("This leave request has already been reviewed, so it can't be changed.", MsgBoxStyle.Information, "Not Pending")
            Exit Sub
        End If

        OpenRequest(CInt(item.SubItems(0).Text))
    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        If selectedRequestId = -1 Then
            MsgBox("Select a pending leave request to delete.", MsgBoxStyle.Information, "No Request Selected")
            Exit Sub
        End If

        If MsgBox("Are you sure you want to delete this leave request?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Delete Confirmation") = MsgBoxResult.Yes Then
            Try
                LeaveLogic.DeleteLeaveRequest(selectedRequestId, loggedinemployeeid)
            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Not Deleted")
                Exit Sub
            End Try

            selectedRequestId = -1
            fill()
            Toast.Notify("Leave request deleted successfully!")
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
        Responsive.Fill(Me.lvleavereq)
        Responsive.Follow(Me.RectangleShape2, Responsive.Follows.Width Or Responsive.Follows.Height)
    End Sub
End Class
