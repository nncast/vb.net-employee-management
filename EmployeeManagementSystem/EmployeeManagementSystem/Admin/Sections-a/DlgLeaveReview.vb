Imports Sash.UI.Controls

' Reviewing one pending leave request. The caller sets RecordID to the request
' it picked and reads the DialogResult: OK means the request was approved or
' rejected and the list behind needs refilling.
'
' The dates stay editable, so a request can be approved for a shorter run than
' the employee asked for; the reason is theirs to write, so it is read-only here.
Public Class DlgLeaveReview
    Public Property RecordID As Integer

    Private Sub DlgLeaveReview_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lbltitle.Text = "Review leave request"
        lblrecordid.Text = "#" & RecordID.ToString()
        txtreason.ReadOnly = True
        LoadRecord()
        dtpdatefrom.Select()
    End Sub

    Private Sub LoadRecord()
        GetQuery("SELECT lr.datefrom, lr.dateto, lr.reason, CONCAT(e.lastname, ', ', e.firstname) AS employeename " &
                 "FROM tblleaverequests lr INNER JOIN tblemployee e ON lr.employeeid = e.id " &
                 "WHERE lr.id = @id AND lr.status = 'Pending'",
                 "dlgreview", P("@id", RecordID))
        If ds.Tables("dlgreview").Rows.Count = 0 Then
            MsgBox("That leave request is no longer pending.", MsgBoxStyle.Information, "Not Pending")
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
            Exit Sub
        End If

        Dim row As DataRow = ds.Tables("dlgreview").Rows(0)
        Me.Text = "Review leave request"
        lbltitle.Text = row("employeename").ToString()
        dtpdatefrom.Value = Convert.ToDateTime(row("datefrom"))
        dtpdateto.Value = Convert.ToDateTime(row("dateto"))
        txtreason.Text = row("reason").ToString()
    End Sub

    Private Sub btnapprove_Click(sender As Object, e As EventArgs) Handles btnapprove.Click
        If Not SashField.AllFilled(dtpdatefrom, dtpdateto) Then Exit Sub

        Dim marked As Integer
        Try
            marked = LeaveLogic.ApproveLeave(RecordID, dtpdatefrom.Value.Value, dtpdateto.Value.Value)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Not Approved")
            ' The list behind is refilled either way: the request may have moved on.
            Me.DialogResult = DialogResult.OK
            Me.Close()
            Exit Sub
        End Try

        MsgBox("Leave request approved and attendance updated (" & marked & " day(s) marked On Leave).", MsgBoxStyle.Information, "Status Updated")
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btnreject_Click(sender As Object, e As EventArgs) Handles btnreject.Click
        Try
            LeaveLogic.RejectLeave(RecordID)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Not Rejected")
            Me.DialogResult = DialogResult.OK
            Me.Close()
            Exit Sub
        End Try

        MsgBox("Leave request rejected.", MsgBoxStyle.Information, "Status Updated")
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class
