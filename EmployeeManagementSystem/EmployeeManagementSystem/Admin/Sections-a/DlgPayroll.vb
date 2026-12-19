' Adding and editing a payroll record both happen here, with the employee
' picker beside the fields. The caller sets RecordID -- 0 to add, a record id
' to edit -- and reads the DialogResult: OK means the record was written.
Public Class DlgPayroll
    ' 0 means a new payroll record.
    Public Property RecordID As Integer

    Private Sub DlgPayroll_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        fillEmployeeList()

        If RecordID > 0 Then
            Me.Text = "Edit payroll record"
            lbltitle.Text = "Edit payroll record"
            lblrecordid.Text = "#" & RecordID.ToString()
            LoadRecord()
        Else
            Me.Text = "New payroll record"
            lbltitle.Text = "New payroll record"
            lblrecordid.Text = "new"
            dtppaymentdate.Value = Today
        End If

        lvemp.Select()
    End Sub

    Public Sub fillEmployeeList()
        Dim search As String = txtsearchemp.Text.Trim()
        Dim query As String = "SELECT e.id, CONCAT(e.firstname, ' ', e.lastname) AS fullname, d.deptname, e.salary " &
                              "FROM tblemployee e LEFT JOIN tbldepartment d ON e.departmentid = d.id"
        If search <> "" Then
            query &= " WHERE e.firstname LIKE @s OR e.lastname LIKE @s"
        End If
        GetQuery(query, "dlgpayemp", P("@s", "%" & search & "%"))
        lvemp.Items.Clear()
        For Each r As DataRow In ds.Tables("dlgpayemp").Rows
            With lvemp.Items.Add(r("id").ToString())
                .SubItems.Add(r("fullname").ToString())
                .SubItems.Add(r("deptname").ToString())
                .SubItems.Add(r("salary").ToString())
            End With
        Next
    End Sub

    Private Sub LoadRecord()
        ' Salary as it was when paid, not the employee's current salary, so an
        ' old record keeps its pay when it is edited.
        GetQuery("SELECT employeeid, (netsalary - allowance + tax) AS salary, allowance, tax, paymentdate " &
                 "FROM tblpayroll WHERE id = @id", "dlgpayroll", P("@id", RecordID))
        If ds.Tables("dlgpayroll").Rows.Count = 0 Then
            MsgBox("That payroll record is no longer there.", MsgBoxStyle.Information, "Not Found")
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
            Exit Sub
        End If

        Dim row As DataRow = ds.Tables("dlgpayroll").Rows(0)
        txtempid.Text = row("employeeid").ToString()
        txtsalary.Text = row("salary").ToString()
        txtallowance.Text = row("allowance").ToString()
        txttax.Text = row("tax").ToString()
        dtppaymentdate.Value = CDate(row("paymentdate"))
        HighlightEmployee(row("employeeid").ToString())
    End Sub

    ' Show which employee the record belongs to in the list beside the fields.
    Private Sub HighlightEmployee(employeeId As String)
        For Each item As ListViewItem In lvemp.Items
            If item.SubItems(0).Text = employeeId Then
                item.Selected = True
                item.EnsureVisible()
                Exit For
            End If
        Next
    End Sub

    ' Picking an employee fills in their current salary as a starting point.
    Private Sub lvemp_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvemp.SelectedIndexChanged
        If lvemp.SelectedItems.Count = 0 Then Exit Sub
        txtempid.Text = lvemp.SelectedItems(0).SubItems(0).Text
        If RecordID = 0 Then txtsalary.Text = lvemp.SelectedItems(0).SubItems(3).Text
    End Sub

    Private Sub txtsearchemp_TextChanged(sender As Object, e As EventArgs) Handles txtsearchemp.TextChanged
        fillEmployeeList()
    End Sub

    Private Function TryReadAmount(box As TextBox, label As String, ByRef value As Decimal) As Boolean
        Dim raw As String = box.Text.Trim()
        If raw = "" Then value = 0 : Return True
        If Decimal.TryParse(raw, value) AndAlso value >= 0 Then Return True
        MsgBox(label & " must be a number (0 or more).", MsgBoxStyle.Exclamation)
        Return False
    End Function

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If txtempid.Text.Trim() = "" Then
            MsgBox("Please select an employee.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        Dim empid As Integer
        If Not Integer.TryParse(txtempid.Text.Trim(), empid) Then
            MsgBox("Employee ID " & txtempid.Text.Trim() & " was not found. Pick an employee from the list.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        Dim salary, allowance, tax As Decimal
        If Not TryReadAmount(txtsalary, "Salary", salary) Then Exit Sub
        If Not TryReadAmount(txtallowance, "Allowance", allowance) Then Exit Sub
        If Not TryReadAmount(txttax, "Tax", tax) Then Exit Sub

        Try
            RecordsLogic.SavePayroll(RecordID, empid, dtppaymentdate.Value, salary, allowance, tax)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation)
            Exit Sub
        End Try

        Toast.Notify(If(RecordID > 0, "Payroll record updated successfully!", "Payroll record added successfully!"))
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class
