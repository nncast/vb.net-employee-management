' Adding and editing a department both happen here. The caller sets RecordID --
' 0 to add, a department id to edit -- and reads the DialogResult: OK means the
' department was written, anything else means nothing was.
Public Class DlgDepartment
    ' 0 means a new department.
    Public Property RecordID As Integer

    Private Sub DlgDepartment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If RecordID > 0 Then
            Me.Text = "Edit department"
            lbltitle.Text = "Edit department"
            lblrecordid.Text = "#" & RecordID.ToString()
            LoadRecord()
        Else
            Me.Text = "New department"
            lbltitle.Text = "New department"
            lblrecordid.Text = "new"
        End If

        txtdeptname.Select()
    End Sub

    Private Sub LoadRecord()
        GetQuery("SELECT deptname FROM tbldepartment WHERE id = @id", "dlgdepartment", P("@id", RecordID))
        If ds.Tables("dlgdepartment").Rows.Count = 0 Then
            MsgBox("That department is no longer there.", MsgBoxStyle.Information, "Not Found")
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
            Exit Sub
        End If
        txtdeptname.Text = ds.Tables("dlgdepartment").Rows(0)("deptname").ToString()
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        Dim deptname As String = txtdeptname.Text.Trim()
        If deptname = "" Then
            MsgBox("Department name is required!", MsgBoxStyle.Critical, "Validation Error")
            Exit Sub
        End If

        Try
            RecordsLogic.SaveDepartment(RecordID, deptname)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
            Exit Sub
        End Try

        Toast.Notify(If(RecordID > 0, "Department updated successfully!", "Department added successfully!"))
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class
