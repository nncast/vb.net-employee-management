' Filing and editing one of your own leave requests. The caller sets RecordID
' -- 0 to file a new one, a request id to edit a pending one -- and reads the
' DialogResult: OK means the request was written.
Public Class DlgLeaveRequest
    ' 0 means a new leave request.
    Public Property RecordID As Integer

    Private Sub DlgLeaveRequest_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If RecordID > 0 Then
            Me.Text = "Edit leave request"
            lbltitle.Text = "Edit leave request"
            lblrecordid.Text = "#" & RecordID.ToString()
            LoadRecord()
        Else
            Me.Text = "New leave request"
            lbltitle.Text = "New leave request"
            lblrecordid.Text = "new"
            dtpdatefrom.Value = DateTime.Now
            dtpdateto.Value = DateTime.Now
        End If

        dtpdatefrom.Select()
    End Sub

    Private Sub LoadRecord()
        ' Only your own request, so an id typed by someone else finds nothing.
        GetQuery("SELECT datefrom, dateto, reason FROM tblleaverequests WHERE id = @id AND employeeid = @e",
                 "dlgleave", P("@id", RecordID), P("@e", loggedinemployeeid))
        If ds.Tables("dlgleave").Rows.Count = 0 Then
            MsgBox("That leave request is no longer there.", MsgBoxStyle.Information, "Not Found")
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
            Exit Sub
        End If

        Dim row As DataRow = ds.Tables("dlgleave").Rows(0)
        dtpdatefrom.Value = Convert.ToDateTime(row("datefrom"))
        dtpdateto.Value = Convert.ToDateTime(row("dateto"))
        txtreason.Text = row("reason").ToString()
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        Dim reason As String = txtreason.Text.Trim()
        If reason = "" Then
            MsgBox("Please provide a reason for the leave request.", MsgBoxStyle.Exclamation, "Missing Information")
            txtreason.Select()
            Exit Sub
        End If

        Try
            If RecordID > 0 Then
                ' Only the employee's own request, and only while it is still pending.
                LeaveLogic.UpdateLeaveRequest(RecordID, loggedinemployeeid, dtpdatefrom.Value.Date, dtpdateto.Value.Date, reason)
            Else
                LeaveLogic.RequestLeave(loggedinemployeeid, dtpdatefrom.Value.Date, dtpdateto.Value.Date, reason)
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Not Saved")
            Exit Sub
        End Try

        Toast.Notify(If(RecordID > 0, "Leave request updated successfully!", "Your leave request has been submitted successfully!"))
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class
