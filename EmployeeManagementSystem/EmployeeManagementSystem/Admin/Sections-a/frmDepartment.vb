Public Class frmDepartment
    Public deptid As Integer = Nothing

    Private Sub frmDepartment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()
        fill()
    End Sub

    Private Sub txtsearch_TextChanged(sender As Object, e As EventArgs) Handles txtsearch.TextChanged
        fill()
    End Sub

    Public Sub fill()
        Dim search As String = txtsearch.Text.Trim()
        Dim query As String = "SELECT id, deptname FROM tbldepartment"
        If search <> "" Then query &= " WHERE id LIKE @s OR deptname LIKE @s"

        GetQuery(query, "tbldepartment", P("@s", "%" & search & "%"))
        lvdept.Items.Clear()

        For Each row As DataRow In ds.Tables("tbldepartment").Rows
            With lvdept.Items.Add(row("id").ToString())
                .SubItems.Add(row("deptname").ToString())
            End With
        Next
    End Sub

    ' New, Update and the list's double-click all go through the same dialog:
    ' it takes the department id -- 0 to add -- and answers with its DialogResult.
    Private Sub OpenDepartment(recordId As Integer)
        Using dlg As New DlgDepartment()
            dlg.RecordID = recordId
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                fill()
                deptid = Nothing
            End If
        End Using
    End Sub

    Private Sub btnnew_Click(sender As Object, e As EventArgs) Handles btnnew.Click
        OpenDepartment(0)
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If deptid = Nothing Then
            MsgBox("Select a department to update.", MsgBoxStyle.Information, "No Selection")
            Exit Sub
        End If
        OpenDepartment(deptid)
    End Sub

    Private Sub lvdept_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvdept.SelectedIndexChanged
        If lvdept.SelectedItems.Count = 0 Then
            deptid = Nothing
            Exit Sub
        End If
        deptid = CInt(lvdept.SelectedItems(0).SubItems(0).Text)
    End Sub

    Private Sub lvdept_DoubleClick(sender As Object, e As EventArgs) Handles lvdept.DoubleClick
        If lvdept.SelectedItems.Count = 0 Then Exit Sub
        OpenDepartment(CInt(lvdept.SelectedItems(0).SubItems(0).Text))
    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        If deptid = Nothing Then
            MsgBox("Select a department to delete.", MsgBoxStyle.Information, "No Selection")
            Exit Sub
        End If

        If MsgBox("Are you sure you want to delete this department?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Confirm Delete") = MsgBoxResult.Yes Then
            Try
                RecordsLogic.DeleteDepartment(deptid)
            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Department In Use")
                Exit Sub
            End Try

            deptid = Nothing
            fill()
            Toast.Notify("Department deleted successfully!")
        End If
    End Sub

    ' Window resizing. Holds the window to the size this layout was drawn
    ' for, and keeps the drawn panels in step with the anchored ones.
    Private Sub ResponsiveLoad(sender As Object, e As EventArgs) Handles MyBase.Load
        Responsive.Hold(Me)
        Ui.TrackButtons(Me)
        Responsive.Fill(Me.lvdept)
        Responsive.Follow(Me.RectangleShape2, Responsive.Follows.Width Or Responsive.Follows.Height)
    End Sub
End Class
