Public Class frmEmployee
    Public adding As Boolean = False
    Public updating As Boolean = False
    Public employeeid As Integer = Nothing
    Private ReadOnly passwordTip As New ToolTip()

    Private Sub EmployeeForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()

        passwordTip.SetToolTip(txtpassword, "New employees get a random temporary password. When updating, leave blank to keep the current password.")
        loadform()
    End Sub

    Public Sub loadform()
        btnnew.Enabled = True
        btnsave.Enabled = False
        pnlinput.Enabled = False

        locknew.Visible = False
        lockupdate.Visible = False
        lockdelete.Visible = False
        locksave.Visible = True
    End Sub

    Dim dtDept As New DataTable()
    Dim dtPosition As New DataTable()

    Public Sub fillDepartments()
        dtDept.Clear()

        GetQuery("SELECT id, deptname FROM tbldepartment ORDER BY deptname", "department")
        dtDept = ds.Tables("department").Copy()

        cmbdept.DataSource = dtDept
        cmbdept.DisplayMember = "deptname"
        cmbdept.ValueMember = "id"
        cmbdept.SelectedIndex = -1
    End Sub

    Public Sub fillPositions()
        dtPosition.Clear()

        If cmbdept.SelectedIndex <> -1 Then
            Dim selectedDeptId As Integer = CType(cmbdept.SelectedValue, Integer)
            GetQuery("SELECT id, positiontitle FROM tblposition WHERE departmentid = @d ORDER BY positiontitle", "position", P("@d", selectedDeptId))
            dtPosition = ds.Tables("position").Copy()

            cmbposition.DataSource = dtPosition
            cmbposition.DisplayMember = "positiontitle"
            cmbposition.ValueMember = "id"
            cmbposition.SelectedIndex = -1
        End If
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

        If ds.Tables("tblemployee").Rows.Count > 0 Then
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
        End If
    End Sub

    Public Sub clearfields()
        txtfname.Clear()
        txtlname.Clear()
        cmbsex.SelectedIndex = -1
        cmbmaritalstatus.SelectedIndex = -1
        dtbdob.Value = New DateTime(2000, 1, 1)
        cmbdept.SelectedIndex = -1
        cmbposition.SelectedIndex = -1
        txtsalary.Clear()
        txtusername.Clear()
        txtpassword.Clear()
        cmbrole.SelectedIndex = -1
    End Sub

    Private Sub btnnew_Click(sender As Object, e As EventArgs) Handles btnnew.Click
        enablebuttons()
        clearfields()
        employeeid = Nothing
        adding = True
        pnlinput.Enabled = True
        ' Random temporary password (shown so the admin can give it to the employee).
        txtpassword.Text = GenerateTemporaryPassword()
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If employeeid = Nothing Then
            MsgBox("Select an employee to update.", MsgBoxStyle.Information, "No Selection")
            Exit Sub
        End If

        enablebuttons()
        updating = True
        pnlinput.Enabled = True
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If Not (adding Or updating) Then Exit Sub

        If txtfname.Text.Trim() = Nothing Or txtlname.Text.Trim() = Nothing Or cmbsex.SelectedIndex = -1 Or cmbmaritalstatus.SelectedIndex = -1 Or cmbdept.SelectedIndex = -1 Or cmbposition.SelectedIndex = -1 Or txtsalary.Text.Trim() = Nothing Or cmbrole.SelectedIndex = -1 Then
            MsgBox("Please complete all selections: sex, marital status, department, position, and role.", MsgBoxStyle.Critical, "Validation Error")
            Return
        End If

        Dim salary As Decimal
        If Not Decimal.TryParse(txtsalary.Text.Trim(), salary) OrElse salary < 0 Then
            MsgBox("Salary must be a number (0 or more)!", MsgBoxStyle.Critical, "Validation Error")
            Exit Sub
        End If

        If dtbdob.Value.Date >= Today Then
            MsgBox("Date of birth must be in the past.", MsgBoxStyle.Critical, "Validation Error")
            Exit Sub
        End If

        Dim username As String = txtusername.Text.Trim()
        Dim password As String = txtpassword.Text.Trim()

        If username = "" Then
            MsgBox("Username is required!", MsgBoxStyle.Critical, "Validation Error")
            Exit Sub
        End If

        Dim hasLogin As Boolean = updating AndAlso CInt(GetValue("SELECT COUNT(*) FROM tbllogin WHERE employeeid = @id", P("@id", employeeid))) > 0
        If password = "" And Not hasLogin Then
            MsgBox("A password is required for a new account.", MsgBoxStyle.Critical, "Validation Error")
            Exit Sub
        End If
        If password <> "" And password.Length < MinPasswordLength Then
            MsgBox("Password must be at least " & MinPasswordLength & " characters.", MsgBoxStyle.Critical, "Validation Error")
            Exit Sub
        End If

        ' Whether the username is free is EmployeeLogic's to say, so it is not
        ' asked here as well: two copies of a rule drift apart.
        Dim details As New EmployeeLogic.EmployeeDetails With {
            .FirstName = txtfname.Text.Trim(),
            .LastName = txtlname.Text.Trim(),
            .Sex = cmbsex.SelectedItem.ToString(),
            .MaritalStatus = cmbmaritalstatus.SelectedItem.ToString(),
            .DateOfBirth = dtbdob.Value,
            .PositionID = CInt(cmbposition.SelectedValue),
            .DepartmentID = CInt(cmbdept.SelectedValue),
            .Salary = salary,
            .Username = username,
            .Password = password,
            .Role = cmbrole.SelectedItem.ToString()
        }

        Dim wasAdding As Boolean = adding
        Try
            employeeid = EmployeeLogic.SaveEmployee(If(adding, 0, employeeid), details)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Not Saved")
            Exit Sub
        End Try

        adding = False
        updating = False
        If wasAdding Then
            MsgBox("Employee added successfully!" & vbCrLf & vbCrLf & "Username: " & username & vbCrLf & "Temporary password: " & password & vbCrLf & vbCrLf &
                   "Give these to the employee and ask them to change the password under Profile.", MsgBoxStyle.Information, "Success")
        Else
            Toast.Notify("Employee updated successfully!")
        End If

        employeeid = Nothing
        fill()
        clearfields()
        disablebuttons()
        pnlinput.Enabled = False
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
            clearfields()
            Toast.Notify("Employee deleted successfully!")
        End If
    End Sub

    Private Sub lvemployee_DoubleClick(sender As Object, e As EventArgs) Handles lvemployee.DoubleClick
        If adding Or updating Or lvemployee.SelectedItems.Count = 0 Then Exit Sub

        employeeid = CInt(lvemployee.SelectedItems(0).SubItems(0).Text)

        GetQuery("SELECT e.id, e.firstname, e.lastname, e.sex, e.maritalstatus, e.dob, e.salary, l.username, l.role, e.departmentid, e.positionid " & _
                 "FROM tblemployee e " & _
                 "LEFT JOIN tbllogin l ON e.id = l.employeeid " & _
                 "WHERE e.id = @id", "tblemployee", P("@id", employeeid))
        If ds.Tables("tblemployee").Rows.Count = 0 Then Exit Sub

        Dim row As DataRow = ds.Tables("tblemployee").Rows(0)
        Dim deptid As Integer = row.Item("departmentid")
        Dim positionid As Integer = row.Item("positionid")

        txtfname.Text = row.Item("firstname").ToString()
        txtlname.Text = row.Item("lastname").ToString()
        cmbsex.SelectedItem = row.Item("sex").ToString()
        cmbmaritalstatus.SelectedItem = row.Item("maritalstatus").ToString()
        dtbdob.Value = CDate(row.Item("dob"))
        txtsalary.Text = row.Item("salary").ToString()

        txtusername.Text = row.Item("username").ToString()
        txtpassword.Clear()
        cmbrole.SelectedItem = row.Item("role").ToString()

        fillDepartments()
        cmbdept.SelectedValue = deptid
        fillPositions()
        cmbposition.SelectedValue = positionid

        btnupdate.Enabled = True
        btndelete.Enabled = True


        lockupdate.Visible = False
        lockdelete.Visible = False
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        If adding Then
            If MsgBox("Are you sure you want to cancel adding new employee?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Cancel") = MsgBoxResult.Yes Then
                adding = False
            Else
                Exit Sub
            End If
        ElseIf updating Then
            If MsgBox("Are you sure you want to cancel updating employee information?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Cancel") = MsgBoxResult.Yes Then
                updating = False
            Else
                Exit Sub
            End If
        End If

        employeeid = Nothing
        disablebuttons()
        clearfields()
        pnlinput.Enabled = False
    End Sub

    ' Suggests a username from the name; the password is a random one set in btnnew_Click.
    Public Sub newaccount()
        txtusername.Text = (txtlname.Text & txtfname.Text).Replace(" ", "").ToLower()
    End Sub

    Private Sub txtfname_TextChanged(sender As Object, e As EventArgs) Handles txtfname.TextChanged
        If adding Then
            newaccount()
        End If
    End Sub

    Private Sub txtlname_TextChanged(sender As Object, e As EventArgs) Handles txtlname.TextChanged
        If adding Then
            newaccount()
        End If
    End Sub

    Private Sub cmbdept_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbdept.SelectedIndexChanged
        If cmbdept.SelectedIndex <> -1 AndAlso cmbdept.SelectedValue IsNot Nothing Then
            Dim deptId As Integer
            If Integer.TryParse(cmbdept.SelectedValue.ToString(), deptId) Then
                fillPositions()
            End If
            cmbposition.Enabled = True
        Else
            cmbposition.DataSource = Nothing
            cmbposition.Enabled = False
        End If
    End Sub

    Public Sub enablebuttons()
        btnnew.Enabled = 0
        btnupdate.Enabled = 0
        btndelete.Enabled = 0
        btncancel.Enabled = 1
        btnsave.Enabled = 1

        locknew.Visible = True
        lockupdate.Visible = True
        lockdelete.Visible = True
        locksave.Visible = False
    End Sub

    Public Sub disablebuttons()
        btnnew.Enabled = 1
        btnupdate.Enabled = 1
        btndelete.Enabled = 1
        btncancel.Enabled = 1
        btnsave.Enabled = 0

        locknew.Visible = False
        lockupdate.Visible = False
        lockdelete.Visible = False
        locksave.Visible = True
    End Sub


    ' Window resizing. Holds the window to the size this layout was drawn
    ' for, and keeps the drawn panels in step with the anchored ones.
    Private Sub ResponsiveLoad(sender As Object, e As EventArgs) Handles MyBase.Load
        Responsive.Hold(Me)
        Ui.TrackButtons(Me)
        Responsive.Fill(Me.lvemployee)
        Responsive.Follow(Me.RectangleShape2, Responsive.Follows.Width Or Responsive.Follows.Height)
        Responsive.Follow(Me.RectangleShape1, Responsive.Follows.Width)
    End Sub
End Class
