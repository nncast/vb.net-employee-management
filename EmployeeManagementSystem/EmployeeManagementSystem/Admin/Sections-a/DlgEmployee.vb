' Adding and editing an employee both happen here, along with their login.
' The caller sets RecordID -- 0 to add, an employee id to edit -- and reads the
' DialogResult: OK means the employee was written, anything else means nothing was.
Public Class DlgEmployee
    ' 0 means a new employee.
    Public Property RecordID As Integer

    Private ReadOnly passwordTip As New ToolTip()

    Private Sub DlgEmployee_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        passwordTip.SetToolTip(txtpassword, "New employees get a random temporary password. When updating, leave blank to keep the current password.")
        fillDepartments()

        If RecordID > 0 Then
            Me.Text = "Edit employee"
            lbltitle.Text = "Edit employee"
            lblrecordid.Text = "#" & RecordID.ToString()
            LoadRecord()
        Else
            Me.Text = "New employee"
            lbltitle.Text = "New employee"
            lblrecordid.Text = "new"
            dtbdob.Value = New DateTime(2000, 1, 1)
            ' Random temporary password (shown so the admin can give it to the employee).
            txtpassword.Text = GenerateTemporaryPassword()
        End If

        txtfname.Select()
    End Sub

    Private Sub fillDepartments()
        GetQuery("SELECT id, deptname FROM tbldepartment ORDER BY deptname", "dlgempdept")
        ' The members are named before the rows arrive: binding first makes the
        ' list pick its own row and fire SelectedIndexChanged while SelectedValue
        ' is still the whole row rather than the id the cascade reads.
        cmbdept.DisplayMember = "deptname"
        cmbdept.ValueMember = "id"
        cmbdept.DataSource = ds.Tables("dlgempdept").Copy()
        cmbdept.SelectedIndex = -1
    End Sub

    Private Sub fillPositions()
        If cmbdept.SelectedIndex = -1 Then Exit Sub
        GetQuery("SELECT id, positiontitle FROM tblposition WHERE departmentid = @d ORDER BY positiontitle",
                 "dlgemppos", P("@d", CInt(cmbdept.SelectedValue)))
        cmbposition.DisplayMember = "positiontitle"
        cmbposition.ValueMember = "id"
        cmbposition.DataSource = ds.Tables("dlgemppos").Copy()
        cmbposition.SelectedIndex = -1
    End Sub

    Private Sub LoadRecord()
        GetQuery("SELECT e.firstname, e.lastname, e.sex, e.maritalstatus, e.dob, e.salary, " &
                 "l.username, l.role, e.departmentid, e.positionid " &
                 "FROM tblemployee e LEFT JOIN tbllogin l ON e.id = l.employeeid " &
                 "WHERE e.id = @id", "dlgemployee", P("@id", RecordID))
        If ds.Tables("dlgemployee").Rows.Count = 0 Then
            MsgBox("That employee is no longer there.", MsgBoxStyle.Information, "Not Found")
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
            Exit Sub
        End If

        Dim row As DataRow = ds.Tables("dlgemployee").Rows(0)
        txtfname.Text = row("firstname").ToString()
        txtlname.Text = row("lastname").ToString()
        cmbsex.SelectedItem = row("sex").ToString()
        cmbmaritalstatus.SelectedItem = row("maritalstatus").ToString()
        dtbdob.Value = CDate(row("dob"))
        txtsalary.Text = row("salary").ToString()
        txtusername.Text = row("username").ToString()
        txtpassword.Clear()
        cmbrole.SelectedItem = row("role").ToString()

        cmbdept.SelectedValue = row("departmentid")
        fillPositions()
        cmbposition.SelectedValue = row("positionid")
    End Sub

    Private Sub cmbdept_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbdept.SelectedIndexChanged
        If cmbdept.SelectedIndex <> -1 AndAlso cmbdept.SelectedValue IsNot Nothing Then
            fillPositions()
            cmbposition.Enabled = True
        Else
            cmbposition.DataSource = Nothing
            cmbposition.Enabled = False
        End If
    End Sub

    ' Suggests a username from the name, for a new employee only.
    Private Sub SuggestUsername(sender As Object, e As EventArgs) Handles txtfname.TextChanged, txtlname.TextChanged
        If RecordID = 0 Then txtusername.Text = (txtlname.Text & txtfname.Text).Replace(" ", "").ToLower()
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If txtfname.Text.Trim() = "" Or txtlname.Text.Trim() = "" Or cmbsex.SelectedIndex = -1 Or
           cmbmaritalstatus.SelectedIndex = -1 Or cmbdept.SelectedIndex = -1 Or cmbposition.SelectedIndex = -1 Or
           txtsalary.Text.Trim() = "" Or cmbrole.SelectedIndex = -1 Then
            MsgBox("Please complete all selections: sex, marital status, department, position, and role.", MsgBoxStyle.Critical, "Validation Error")
            Exit Sub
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

        Dim hasLogin As Boolean = RecordID > 0 AndAlso
            CInt(GetValue("SELECT COUNT(*) FROM tbllogin WHERE employeeid = @id", P("@id", RecordID))) > 0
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

        Dim wasAdding As Boolean = RecordID = 0
        Try
            RecordID = EmployeeLogic.SaveEmployee(RecordID, details)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Not Saved")
            Exit Sub
        End Try

        If wasAdding Then
            MsgBox("Employee added successfully!" & vbCrLf & vbCrLf & "Username: " & username & vbCrLf & "Temporary password: " & password & vbCrLf & vbCrLf &
                   "Give these to the employee and ask them to change the password under Profile.", MsgBoxStyle.Information, "Success")
        Else
            Toast.Notify("Employee updated successfully!")
        End If

        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class
