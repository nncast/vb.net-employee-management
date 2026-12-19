Public Class frmLeave
    Private Sub frmLeave_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()
        fill()
    End Sub

    Public Sub fill()
        Dim search As String = txtsearch.Text.Trim()
        Dim searchLeave As String = txtsearchleave.Text.Trim()

        Dim pendingQuery As String = "SELECT lr.id, CONCAT(e.lastname, ', ', e.firstname) AS employeename, lr.datefrom, lr.dateto, lr.reason " & _
                                      "FROM tblleaverequests lr " & _
                                      "INNER JOIN tblemployee e ON lr.employeeid = e.id " & _
                                      "WHERE lr.status = 'Pending'"

        If searchLeave <> "" Then
            pendingQuery &= " AND (e.firstname LIKE @s OR e.lastname LIKE @s OR lr.reason LIKE @s)"
        End If

        pendingQuery &= " ORDER BY lr.datefrom ASC"

        GetQuery(pendingQuery, "pending", P("@s", "%" & searchLeave & "%"))
        lvpendingleave.Items.Clear()
        For Each row As DataRow In ds.Tables("pending").Rows
            Dim item As New ListViewItem(row("id").ToString())
            item.SubItems.Add(row("employeename").ToString())
            item.SubItems.Add(Convert.ToDateTime(row("datefrom")).ToString("yyyy-MM-dd"))
            item.SubItems.Add(Convert.ToDateTime(row("dateto")).ToString("yyyy-MM-dd"))
            item.SubItems.Add(row("reason").ToString())
            lvpendingleave.Items.Add(item)
        Next

        Dim historyQuery As String = "SELECT lr.id, CONCAT(e.lastname, ', ', e.firstname) AS employeename, lr.datefrom, lr.dateto, lr.reason, lr.status " & _
                                     "FROM tblleaverequests lr " & _
                                     "INNER JOIN tblemployee e ON lr.employeeid = e.id " & _
                                     "WHERE lr.status IN ('Approved', 'Rejected')"

        If search <> "" Then
            historyQuery &= " AND (e.firstname LIKE @s OR e.lastname LIKE @s OR lr.reason LIKE @s)"
        End If

        historyQuery &= " ORDER BY lr.datefrom DESC"

        GetQuery(historyQuery, "history", P("@s", "%" & search & "%"))
        lvleavehistory.Items.Clear()
        For Each row As DataRow In ds.Tables("history").Rows
            Dim item As New ListViewItem(row("id").ToString())
            item.SubItems.Add(row("employeename").ToString())
            item.SubItems.Add(Convert.ToDateTime(row("datefrom")).ToString("yyyy-MM-dd"))
            item.SubItems.Add(Convert.ToDateTime(row("dateto")).ToString("yyyy-MM-dd"))
            item.SubItems.Add(row("reason").ToString())
            item.SubItems.Add(row("status").ToString())
            lvleavehistory.Items.Add(item)

            Select Case row("status").ToString()
                Case "Approved"
                    item.ForeColor = Color.FromArgb(26, 127, 55)
                Case "Rejected"
                    item.ForeColor = Color.FromArgb(185, 28, 28)
                Case Else
                    item.ForeColor = Color.FromArgb(27, 3, 29)
            End Select
        Next
    End Sub

    ' Double-clicking a pending request opens the review dialog: it takes the
    ' request id and answers with its DialogResult. Approve and Reject both
    ' come back as OK, so the lists are refilled either way.
    Private Sub lvpendingleave_DoubleClick(sender As Object, e As EventArgs) Handles lvpendingleave.DoubleClick
        If lvpendingleave.SelectedItems.Count = 0 Then Exit Sub

        Using dlg As New DlgLeaveReview()
            dlg.RecordID = CInt(lvpendingleave.SelectedItems(0).SubItems(0).Text)
            If dlg.ShowDialog(Me) = DialogResult.OK Then fill()
        End Using
    End Sub

    Private Sub txtsearch_TextChanged(sender As Object, e As EventArgs) Handles txtsearch.TextChanged
        fill()
    End Sub

    Private Sub txtsearchleave_TextChanged(sender As Object, e As EventArgs) Handles txtsearchleave.TextChanged
        fill()
    End Sub

    ' Window resizing. Holds the window to the size this layout was drawn
    ' for, and keeps the drawn panels in step with the anchored ones.
    Private Sub ResponsiveLoad(sender As Object, e As EventArgs) Handles MyBase.Load
        Responsive.Hold(Me)
        Ui.TrackButtons(Me)
        Responsive.Fill(Me.lvleavehistory)
        Responsive.Follow(Me.RectangleShape1, Responsive.Follows.Width Or Responsive.Follows.Height)
    End Sub
End Class
