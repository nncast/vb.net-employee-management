Public Class frmEmployee
    Public employeeid As Integer = Nothing

    Private Sub EmployeeForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()
        fill()
    End Sub

    Private Sub txtsearch_TextChanged(sender As Object, e As EventArgs) Handles txtsearch.TextChanged
        fill()
    End Sub

    Public Sub fill()
        Dim search As String = txtsearch.Text.Trim()
        ' Passwords are hashed: they are neither listed nor searchable.
        Dim query As String = "SELECT e.id, e.firstname, e.lastname, e.sex, e.maritalstatus, e.dob, p.positiontitle, d.deptname, e.salary, l.username, l.role " & _
                              "FROM tblemployee e " & _
                              "JOIN tblposition p ON e.positionid = p.id " & _
                              "JOIN tbldepartment d ON e.departmentid = d.id " & _
                              "LEFT JOIN tbllogin l ON e.id = l.employeeid"

        If search <> "" Then
            query &= " WHERE (e.id LIKE @s OR e.firstname LIKE @s OR e.lastname LIKE @s OR e.sex LIKE @s OR e.maritalstatus LIKE @s OR e.dob LIKE @s OR " & _
                     "p.positiontitle LIKE @s OR d.deptname LIKE @s OR e.salary LIKE @s OR l.username LIKE @s OR l.role LIKE @s)"
        End If

        GetQuery(query, "tblemployee", P("@s", "%" & search & "%"))

        lvemployee.Items.Clear()

        For Each row As DataRow In ds.Tables("tblemployee").Rows
            With lvemployee.Items.Add(row("id").ToString())
                .SubItems.Add(row("firstname").ToString())
                .SubItems.Add(row("lastname").ToString())
                .SubItems.Add(row("sex").ToString())
                .SubItems.Add(row("maritalstatus").ToString())
                .SubItems.Add(CDate(row("dob")).ToString("yyyy-MM-dd"))
                .SubItems.Add(row("positiontitle").ToString())
                .SubItems.Add(row("deptname").ToString())
                .SubItems.Add(row("salary").ToString())
                .SubItems.Add(row("username").ToString())
                .SubItems.Add(row("role").ToString())
            End With
        Next
    End Sub

    ' New, Update and the list's double-click all go through the same dialog:
    ' it takes the employee id -- 0 to add -- and answers with its DialogResult.
    Private Sub OpenEmployee(recordId As Integer)
        Using dlg As New DlgEmployee()
            dlg.RecordID = recordId
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                fill()
                employeeid = Nothing
            End If
        End Using
    End Sub

    Private Sub btnnew_Click(sender As Object, e As EventArgs) Handles btnnew.Click
        OpenEmployee(0)
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If employeeid = Nothing Then
            MsgBox("Select an employee to update.", MsgBoxStyle.Information, "No Selection")
            Exit Sub
        End If
        OpenEmployee(employeeid)
    End Sub

    Private Sub lvemployee_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvemployee.SelectedIndexChanged
        If lvemployee.SelectedItems.Count = 0 Then
            employeeid = Nothing
            Exit Sub
        End If
        employeeid = CInt(lvemployee.SelectedItems(0).SubItems(0).Text)
    End Sub

    Private Sub lvemployee_DoubleClick(sender As Object, e As EventArgs) Handles lvemployee.DoubleClick
        If lvemployee.SelectedItems.Count = 0 Then Exit Sub
        OpenEmployee(CInt(lvemployee.SelectedItems(0).SubItems(0).Text))
    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        If employeeid = Nothing Then
            MsgBox("Select an employee to delete.", MsgBoxStyle.Information, "No Selection")
            Exit Sub
        End If

        If MsgBox("Are you sure you want to delete this employee? Their login, attendance, leave and payroll records will also be deleted.", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Confirm Delete") = MsgBoxResult.Yes Then
            Try
                EmployeeLogic.DeleteEmployee(employeeid)
            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Critical, "Not Allowed")
                Exit Sub
            End Try

            employeeid = Nothing
            fill()
            Toast.Notify("Employee deleted successfully!")
        End If
    End Sub

    ' Window resizing. Holds the window to the size this layout was drawn
    ' for, and keeps the drawn panels in step with the anchored ones.
    Private Sub ResponsiveLoad(sender As Object, e As EventArgs) Handles MyBase.Load
        Responsive.Hold(Me)
        Ui.TrackButtons(Me)
        Responsive.Fill(Me.lvemployee)
        Responsive.Follow(Me.RectangleShape2, Responsive.Follows.Width Or Responsive.Follows.Height)
    End Sub
End Class
