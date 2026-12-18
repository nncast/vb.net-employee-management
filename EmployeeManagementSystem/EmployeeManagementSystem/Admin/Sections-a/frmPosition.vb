Public Class frmPosition
    Public positionid As Integer = 0
    Public adding As Boolean = False
    Public updating As Boolean = False

    Private Sub frmPosition_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()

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

    Public Sub fillDepartments()
        dtDept.Clear()

        GetQuery("SELECT id, deptname FROM tbldepartment ORDER BY deptname", "department")
        dtDept = ds.Tables("department").Copy()

        cmbdept.DataSource = dtDept
        cmbdept.DisplayMember = "deptname"
        cmbdept.ValueMember = "id"
        cmbdept.SelectedIndex = -1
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
                .Tag = row("departmentid")
            End With
        Next
    End Sub

    Private Sub btnnew_Click(sender As Object, e As EventArgs) Handles btnnew.Click
        enablebuttons()
        clearFields()
        positionid = 0
        adding = True
        pnlinput.Enabled = True
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If positionid = 0 Then
            MsgBox("Please select a position to update.", MsgBoxStyle.Information, "Validation")
            Exit Sub
        End If

        enablebuttons()
        updating = True
        pnlinput.Enabled = True
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If Not (adding Or updating) Then Exit Sub

        If txtposition.Text.Trim = "" Or cmbdept.SelectedIndex = -1 Then
            MsgBox("Please complete the required fields.", MsgBoxStyle.Information, "Validation")
            Exit Sub
        End If

        Dim positionTitle As String = txtposition.Text.Trim
        Dim departmentId As Integer = cmbdept.SelectedValue
        Dim excludeId As Integer = If(updating, positionid, -1)

        Dim wasAdding As Boolean = adding
        Try
            RecordsLogic.SavePosition(If(adding, 0, positionid), positionTitle, departmentId)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Validation")
            Exit Sub
        End Try

        adding = False
        updating = False
        Toast.Notify(If(wasAdding, "Position added successfully!", "Position updated successfully!"))

        positionid = 0
        fill()
        clearFields()
        disableButtons()
        pnlinput.Enabled = False
    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        If positionid = 0 Then
            MsgBox("Please select a position to delete.", MsgBoxStyle.Information, "Validation")
            Exit Sub
        End If

        Dim confirm = MsgBox("Are you sure you want to delete this position?", MsgBoxStyle.YesNo, "Confirm")
        If confirm = MsgBoxResult.No Then Exit Sub

        Try
            RecordsLogic.DeletePosition(positionid)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Position In Use")
            Exit Sub
        End Try

        positionid = 0
        Toast.Notify("Position deleted successfully.")
        fill()
        clearFields()
    End Sub

    Private Sub lvposition_DoubleClick(sender As Object, e As EventArgs) Handles lvposition.DoubleClick
        If adding Or updating Or lvposition.SelectedItems.Count = 0 Then Exit Sub

        Dim selectedItem As ListViewItem = lvposition.SelectedItems(0)

        positionid = CInt(selectedItem.SubItems(0).Text)
        txtposition.Text = selectedItem.SubItems(1).Text
        cmbdept.SelectedValue = selectedItem.Tag

        btnupdate.Enabled = True
        btndelete.Enabled = True

        lockupdate.Visible = False
        lockdelete.Visible = False
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        If adding Then
            If MsgBox("Are you sure you want to cancel adding new position information?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Cancel") = MsgBoxResult.Yes Then
                adding = False
            Else
                Exit Sub
            End If
        ElseIf updating Then
            If MsgBox("Are you sure you want to cancel updating position information?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Cancel") = MsgBoxResult.Yes Then
                updating = False
            Else
                Exit Sub
            End If
        End If

        disableButtons()
        clearFields()
        pnlinput.Enabled = False
        positionid = 0
    End Sub

    Public Sub clearFields()
        txtposition.Clear()
        cmbdept.SelectedIndex = -1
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
