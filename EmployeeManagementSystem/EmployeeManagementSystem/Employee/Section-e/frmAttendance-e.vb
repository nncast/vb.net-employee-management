Public Class frmAttendance_e

    Private Sub frmAttendance_e_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()

    End Sub

    Public Sub clearfields()
        txtsearch.Clear()
    End Sub

    Public Sub fill()
        Dim search As String = txtsearch.Text.Trim()
        Dim query As String = "SELECT * FROM tblattendance WHERE employeeid = @id"

        If search <> "" Then
            query &= " AND (status LIKE @s OR date LIKE @s)"
        End If

        query &= " ORDER BY date ASC"

        GetQuery(query, "attendance", P("@id", loggedinemployeeid), P("@s", "%" & search & "%"))
        lvattendance.Items.Clear()

        Dim count As Integer = 1
        For Each row As DataRow In ds.Tables("attendance").Rows
            Dim item As New ListViewItem(count.ToString())
            item.SubItems.Add(Convert.ToDateTime(row("date")).ToString("yyyy-MM-dd"))
            item.SubItems.Add(If(IsDBNull(row("timein")), "-", row("timein").ToString()))
            item.SubItems.Add(If(IsDBNull(row("timeout")), "-", row("timeout").ToString()))

            Dim statusSubItem = item.SubItems.Add(row("status").ToString())

            item.SubItems.Add(row("id").ToString())
            lvattendance.Items.Add(item)
            count += 1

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

    Private Sub txtsearch_TextChanged(sender As Object, e As EventArgs) Handles txtsearch.TextChanged
        fill()
    End Sub


    ' Window resizing. Holds the window to the size this layout was drawn
    ' for, and keeps the drawn panels in step with the anchored ones.
    Private Sub ResponsiveLoad(sender As Object, e As EventArgs) Handles MyBase.Load
        Responsive.Hold(Me)
        Responsive.Fill(Me.lvattendance)
        Responsive.Follow(Me.RectangleShape1, Responsive.Follows.Width Or Responsive.Follows.Height)
    End Sub
End Class