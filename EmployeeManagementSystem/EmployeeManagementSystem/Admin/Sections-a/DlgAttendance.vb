Imports Sash.UI.Controls

' Adding and editing an attendance record both happen here, with the employee
' picker beside the fields. The caller sets RecordID -- 0 to add, a record id
' to edit -- and reads the DialogResult: OK means the record was written.
Public Class DlgAttendance
    ' 0 means a new attendance record.
    Public Property RecordID As Integer

    Private Shared ReadOnly Statuses As String() = {"Present", "Absent", "Late", "On Leave"}

    Private Sub DlgAttendance_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        fillEmployeeList()

        If RecordID > 0 Then
            Me.Text = "Edit attendance record"
            lbltitle.Text = "Edit attendance record"
            lblrecordid.Text = "#" & RecordID.ToString()
            LoadRecord()
        Else
            Me.Text = "New attendance record"
            lbltitle.Text = "New attendance record"
            lblrecordid.Text = "new"
            dtpdate.Value = Today
            cmbstatus.SelectedIndex = 1
            dtptimein.Value = New TimeSpan(7, 0, 0)
            dtptimeout.Value = Nothing
        End If

        lvemp.Select()
    End Sub

    Public Sub fillEmployeeList()
        Dim search As String = txtsearchemp.Text.Trim()
        Dim query As String = "SELECT e.id, CONCAT(e.firstname, ' ', e.lastname) AS fullname, d.deptname, p.positiontitle FROM tblemployee e " &
                              "LEFT JOIN tbldepartment d ON e.departmentid = d.id " &
                              "LEFT JOIN tblposition p ON e.positionid = p.id"

        If search <> "" Then
            query &= " WHERE e.firstname LIKE @s OR e.lastname LIKE @s"
        End If

        GetQuery(query, "dlgattemp", P("@s", "%" & search & "%"))
        lvemp.Items.Clear()

        For Each row As DataRow In ds.Tables("dlgattemp").Rows
            With lvemp.Items.Add(row("id").ToString())
                .SubItems.Add(row("fullname").ToString())
                .SubItems.Add(row("deptname").ToString())
                .SubItems.Add(row("positiontitle").ToString())
            End With
        Next
    End Sub

    Private Sub LoadRecord()
        GetQuery("SELECT employeeid, date, status, timein, timeout FROM tblattendance WHERE id = @id",
                 "dlgattendance", P("@id", RecordID))
        If ds.Tables("dlgattendance").Rows.Count = 0 Then
            MsgBox("That attendance record is no longer there.", MsgBoxStyle.Information, "Not Found")
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
            Exit Sub
        End If

        Dim row As DataRow = ds.Tables("dlgattendance").Rows(0)
        Dim baseDate As Date = CDate(row("date"))
        txtempid.Text = row("employeeid").ToString()
        HighlightEmployee(txtempid.Text)
        dtpdate.Value = baseDate
        cmbstatus.Text = row("status").ToString()
        ' A time out of midnight is how the table says they have not left yet.
        If dtptimein.Enabled Then
            If Not IsDBNull(row("timein")) Then dtptimein.Value = CType(row("timein"), TimeSpan)
            If Not IsDBNull(row("timeout")) AndAlso CType(row("timeout"), TimeSpan) <> TimeSpan.Zero Then dtptimeout.Value = CType(row("timeout"), TimeSpan)
        End If
    End Sub

    ' Only Present and Late have times worth recording.
    Private Sub cmbstatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbstatus.SelectedIndexChanged
        If cmbstatus.Text = "Present" Or cmbstatus.Text = "Late" Then
            dtptimein.Enabled = True
            dtptimeout.Enabled = True
        Else
            dtptimein.Enabled = False
            dtptimeout.Enabled = False
            dtptimein.Value = Nothing
            dtptimeout.Value = Nothing
        End If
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

    Private Sub lvemp_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvemp.SelectedIndexChanged
        If lvemp.SelectedItems.Count = 0 Then Exit Sub
        txtempid.Text = lvemp.SelectedItems(0).SubItems(0).Text
    End Sub

    Private Sub txtsearchemp_TextChanged(sender As Object, e As EventArgs) Handles txtsearchemp.TextChanged
        fillEmployeeList()
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If Not SashField.AllFilled(txtempid, cmbstatus, dtpdate) Then Exit Sub

        Dim empid As Integer
        If Not Integer.TryParse(txtempid.Text.Trim(), empid) OrElse
           CInt(GetValue("SELECT COUNT(*) FROM tblemployee WHERE id = @id", P("@id", empid))) = 0 Then
            txtempid.Refuse("No such employee")
            Exit Sub
        End If

        Dim status As String = Array.Find(Statuses, Function(s) String.Equals(s, cmbstatus.Text.Trim(), StringComparison.OrdinalIgnoreCase))
        If status Is Nothing Then
            MsgBox("Status must be Present, Absent, Late or On Leave.", MsgBoxStyle.Critical)
            Exit Sub
        End If

        Dim attendanceDate As Date = dtpdate.Value.Value
        If attendanceDate > Today And status <> "On Leave" Then
            dtpdate.Refuse("This date is in the future")
            Exit Sub
        End If

        Dim hasTimes As Boolean = (status = "Present" Or status = "Late")
        If hasTimes Then
            If Not SashField.AllFilled(dtptimein) Then Exit Sub
            ' Time out may stay blank, but not half typed.
            If Not dtptimeout.IsValid Then
                dtptimeout.Focus()
                Exit Sub
            End If
        End If

        Dim timeIn As TimeSpan = If(dtptimein.Value, TimeSpan.Zero)
        Dim timeOut As TimeSpan = If(dtptimeout.Value, TimeSpan.Zero)
        timeIn = New TimeSpan(timeIn.Hours, timeIn.Minutes, timeIn.Seconds)
        timeOut = New TimeSpan(timeOut.Hours, timeOut.Minutes, timeOut.Seconds)

        Try
            RecordsLogic.SaveAttendance(RecordID, empid, attendanceDate, status, timeIn, timeOut)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation)
            Exit Sub
        End Try

        Toast.Notify(If(RecordID > 0, "Attendance updated successfully!", "Attendance added successfully!"))
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class
