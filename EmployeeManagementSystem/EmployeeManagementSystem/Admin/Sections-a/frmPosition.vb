Public Class frmPosition
    Public positionid As Integer = 0

    Private Sub frmPosition_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()
        fill()
    End Sub

    Public Sub fill()
        Dim search As String = txtsearch.Text.Trim()
        Dim query As String = "SELECT p.id, p.positiontitle, d.deptname, p.departmentid " &
                              "FROM tblposition p " &
                              "INNER JOIN tbldepartment d ON p.departmentid = d.id"

        If search <> "" Then
            query &= " WHERE p.positiontitle LIKE @s OR d.deptname LIKE @s"
        End If

        GetQuery(query, "positions", P("@s", "%" & search & "%"))
        lvposition.Items.Clear()

        For Each row As DataRow In ds.Tables("positions").Rows
            With lvposition.Items.Add(row("id").ToString())
                .SubItems.Add(row("positiontitle").ToString())
                .SubItems.Add(row("deptname").ToString())
            End With
        Next
    End Sub

    ' New, Update and the list's double-click all go through the same dialog:
    ' it takes the position id -- 0 to add -- and answers with its DialogResult.
    Private Sub OpenPosition(recordId As Integer)
        Using dlg As New DlgPosition()
            dlg.RecordID = recordId
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                fill()
                positionid = 0
            End If
        End Using
    End Sub

    Private Sub btnnew_Click(sender As Object, e As EventArgs) Handles btnnew.Click
        OpenPosition(0)
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If positionid = 0 Then
            MsgBox("Please select a position to update.", MsgBoxStyle.Information, "Validation")
            Exit Sub
        End If
        OpenPosition(positionid)
    End Sub

    Private Sub lvposition_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvposition.SelectedIndexChanged
        If lvposition.SelectedItems.Count = 0 Then
            positionid = 0
            Exit Sub
        End If
        positionid = CInt(lvposition.SelectedItems(0).SubItems(0).Text)
    End Sub

    Private Sub lvposition_DoubleClick(sender As Object, e As EventArgs) Handles lvposition.DoubleClick
        If lvposition.SelectedItems.Count = 0 Then Exit Sub
        OpenPosition(CInt(lvposition.SelectedItems(0).SubItems(0).Text))
    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        If positionid = 0 Then
            MsgBox("Please select a position to delete.", MsgBoxStyle.Information, "Validation")
            Exit Sub
        End If

        If MsgBox("Are you sure you want to delete this position?", MsgBoxStyle.YesNo, "Confirm") = MsgBoxResult.No Then Exit Sub

        Try
            RecordsLogic.DeletePosition(positionid)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Position In Use")
            Exit Sub
        End Try

        positionid = 0
        Toast.Notify("Position deleted successfully.")
        fill()
    End Sub

    Private Sub txtsearch_TextChanged(sender As Object, e As EventArgs) Handles txtsearch.TextChanged
        fill()
    End Sub

    ' Window resizing. Holds the window to the size this layout was drawn
    ' for, and keeps the drawn panels in step with the anchored ones.
    Private Sub ResponsiveLoad(sender As Object, e As EventArgs) Handles MyBase.Load
        Responsive.Hold(Me)
        Ui.TrackButtons(Me)
        Responsive.Fill(Me.lvposition)
        Responsive.Follow(Me.RectangleShape2, Responsive.Follows.Width Or Responsive.Follows.Height)
    End Sub
End Class
