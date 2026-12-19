' Adding and editing a position both happen here. The caller sets RecordID --
' 0 to add, a position id to edit -- and reads the DialogResult: OK means the
' position was written, anything else means nothing was.
Public Class DlgPosition
    ' 0 means a new position.
    Public Property RecordID As Integer

    Private Sub DlgPosition_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        fillDepartments()

        If RecordID > 0 Then
            Me.Text = "Edit position"
            lbltitle.Text = "Edit position"
            lblrecordid.Text = "#" & RecordID.ToString()
            LoadRecord()
        Else
            Me.Text = "New position"
            lbltitle.Text = "New position"
            lblrecordid.Text = "new"
        End If

        cmbdept.Select()
    End Sub

    Private Sub fillDepartments()
        GetQuery("SELECT id, deptname FROM tbldepartment ORDER BY deptname", "dlgpositiondept")
        cmbdept.DataSource = ds.Tables("dlgpositiondept").Copy()
        cmbdept.DisplayMember = "deptname"
        cmbdept.ValueMember = "id"
        cmbdept.SelectedIndex = -1
    End Sub

    Private Sub LoadRecord()
        GetQuery("SELECT positiontitle, departmentid FROM tblposition WHERE id = @id", "dlgposition", P("@id", RecordID))
        If ds.Tables("dlgposition").Rows.Count = 0 Then
            MsgBox("That position is no longer there.", MsgBoxStyle.Information, "Not Found")
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
            Exit Sub
        End If
        Dim row As DataRow = ds.Tables("dlgposition").Rows(0)
        txtposition.Text = row("positiontitle").ToString()
        cmbdept.SelectedValue = row("departmentid")
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If txtposition.Text.Trim = "" Or cmbdept.SelectedIndex = -1 Then
            MsgBox("Please complete the required fields.", MsgBoxStyle.Information, "Validation")
            Exit Sub
        End If

        Try
            RecordsLogic.SavePosition(RecordID, txtposition.Text.Trim, CInt(cmbdept.SelectedValue))
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Validation")
            Exit Sub
        End Try

        Toast.Notify(If(RecordID > 0, "Position updated successfully!", "Position added successfully!"))
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class
