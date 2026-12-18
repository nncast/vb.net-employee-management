' Reads back the activity trail the logic modules write. This app signs people
' in, so unlike the other systems the trail can say who made each change; a
' line whose employee has since been deleted still shows what was done.
Public Class frmActivityLog

    Public Sub loadform()
        fill()
    End Sub

    Public Sub fill()
        ' A database made before v0.5.0 has no trail table until something is
        ' logged, and an empty list is the honest thing to show until then.
        If Not EnsureActivityLogTable() Then
            lvactivitylog.Items.Clear()
            Return
        End If

        Dim search As String = txtsearch.Text.Trim()
        Dim query As String = "SELECT a.id, a.module, a.action, a.recordid, a.loggedat, " &
                              "CONCAT(e.firstname, ' ', e.lastname) AS who " &
                              "FROM tblactivitylog a " &
                              "LEFT JOIN tblemployee e ON a.employeeid = e.id "

        If search <> "" Then
            query &= "WHERE a.id LIKE @s OR a.module LIKE @s OR a.action LIKE @s OR a.recordid LIKE @s " &
                     "OR a.loggedat LIKE @s OR CONCAT(e.firstname, ' ', e.lastname) LIKE @s "
        End If

        query &= "ORDER BY a.loggedat DESC, a.id DESC"

        GetQuery(query, "activity_log", P("@s", "%" & search & "%"))
        lvactivitylog.Items.Clear()

        For Each row As DataRow In ds.Tables("activity_log").Rows
            Dim item = lvactivitylog.Items.Add(row("id").ToString())
            With item.SubItems
                ' The employee may have been deleted since, which is exactly the
                ' kind of change a trail exists to keep a record of.
                .Add(If(IsDBNull(row("who")), "(account removed)", row("who").ToString()))
                .Add(row("module").ToString())
                .Add(row("action").ToString())
                .Add(If(IsDBNull(row("recordid")), "N/A", "#" & row("recordid").ToString()))
                .Add(Convert.ToDateTime(row("loggedat")).ToString("yyyy-MM-dd HH:mm:ss"))
            End With
        Next
    End Sub

    Private Sub frmActivityLog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        fill()
    End Sub

    Private Sub txtsearch_TextChanged(sender As Object, e As EventArgs) Handles txtsearch.TextChanged
        fill()
    End Sub

    ' Window resizing. Holds the window to the size this layout was drawn
    ' for, and keeps the drawn card in step with the anchored list.
    Private Sub ResponsiveLoad(sender As Object, e As EventArgs) Handles MyBase.Load
        Responsive.Hold(Me)
        Responsive.Fill(Me.lvactivitylog)
        Responsive.Follow(Me.RectangleShape1, Responsive.Follows.Width Or Responsive.Follows.Height)
    End Sub
End Class
