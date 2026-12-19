Public Class frmPayroll
    Public selectedPayrollID As Integer = -1

    Private Sub frmPayroll_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()
        fill()
    End Sub

    Public Sub fill()
        Dim search As String = txtsearch.Text.Trim()
        ' Salary as it was when paid (net = salary + allowance - tax is what gets saved), not the
        ' employee's current salary, so old records stay consistent and editing one keeps its pay.
        Dim query As String = "SELECT p.id, p.employeeid, CONCAT(e.firstname, ' ', e.lastname) AS fullname, d.deptname, (p.netsalary - p.allowance + p.tax) AS salary, " &
                              "p.allowance, p.tax, p.netsalary, p.paymentdate " &
                              "FROM tblpayroll p LEFT JOIN tblemployee e ON p.employeeid = e.id " &
                              "LEFT JOIN tbldepartment d ON e.departmentid = d.id"
        If search <> "" Then
            query &= " WHERE e.firstname LIKE @s OR e.lastname LIKE @s"
        End If
        query &= " ORDER BY p.paymentdate DESC"
        GetQuery(query, "pay", P("@s", "%" & search & "%"))
        lvpayroll.Items.Clear()
        For Each r As DataRow In ds.Tables("pay").Rows
            With lvpayroll.Items.Add(r("id").ToString())
                .SubItems.Add(r("fullname").ToString())
                .SubItems.Add(r("deptname").ToString())
                .SubItems.Add(r("salary").ToString())
                .SubItems.Add(r("allowance").ToString())
                .SubItems.Add(r("tax").ToString())
                .SubItems.Add(r("netsalary").ToString())
                .SubItems.Add(CDate(r("paymentdate")).ToShortDateString())
            End With
        Next
    End Sub

    ' New, Update and the list's double-click all go through the same dialog:
    ' it takes the record id -- 0 to add -- and answers with its DialogResult.
    Private Sub OpenPayroll(recordId As Integer)
        Using dlg As New DlgPayroll()
            dlg.RecordID = recordId
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                fill()
                selectedPayrollID = -1
            End If
        End Using
    End Sub

    Private Sub btnnew_Click(sender As Object, e As EventArgs) Handles btnnew.Click
        OpenPayroll(0)
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If selectedPayrollID = -1 Then
            MsgBox("Select a payroll record first.", MsgBoxStyle.Information)
            Exit Sub
        End If
        OpenPayroll(selectedPayrollID)
    End Sub

    Private Sub lvpayroll_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvpayroll.SelectedIndexChanged
        If lvpayroll.SelectedItems.Count = 0 Then
            selectedPayrollID = -1
            Exit Sub
        End If
        selectedPayrollID = CInt(lvpayroll.SelectedItems(0).SubItems(0).Text)
    End Sub

    Private Sub lvpayroll_DoubleClick(sender As Object, e As EventArgs) Handles lvpayroll.DoubleClick
        If lvpayroll.SelectedItems.Count = 0 Then Exit Sub
        OpenPayroll(CInt(lvpayroll.SelectedItems(0).SubItems(0).Text))
    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        If selectedPayrollID = -1 Then
            MsgBox("Select a payroll record to delete.", MsgBoxStyle.Information)
            Exit Sub
        End If
        If MsgBox("Are you sure you want to delete this record?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.Yes Then
            Try
                RecordsLogic.DeletePayroll(selectedPayrollID)
            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
                Exit Sub
            End Try

            selectedPayrollID = -1
            fill()
            Toast.Notify("Payroll record deleted.")
        End If
    End Sub

    Private Sub txtsearch_TextChanged(sender As Object, e As EventArgs) Handles txtsearch.TextChanged
        fill()
    End Sub

    ' Window resizing. Holds the window to the size this layout was drawn
    ' for, and keeps the drawn panels in step with the anchored ones.
    Private Sub ResponsiveLoad(sender As Object, e As EventArgs) Handles MyBase.Load
        Responsive.Hold(Me)
        Ui.TrackButtons(Me)
        Responsive.Fill(Me.lvpayroll)
        Responsive.Follow(Me.RectangleShape3, Responsive.Follows.Width Or Responsive.Follows.Height)
    End Sub
End Class
