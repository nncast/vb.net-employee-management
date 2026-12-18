' Leave requests, and the attendance they move. Approving leave rewrites the
' attendance of every day it covers, so the request and those days are one
' transaction: a half-marked leave would leave an employee absent for part of
' a holiday they were granted. Rule violations are thrown as
' ApplicationException with a message that can be shown to the user as it is.
Module LeaveLogic

    Public Const MaxReasonLength As Integer = 255

    ' An employee files a request for themselves. Returns the new request id.
    Public Function RequestLeave(employeeId As Integer, dateFrom As Date, dateTo As Date, reason As String) As Integer
        CheckRequest(employeeId, dateFrom, dateTo, reason, -1)

        BeginTransaction()
        Try
            Execute("INSERT INTO tblleaverequests (employeeid, datefrom, dateto, reason, status) VALUES (@e, @f, @t, @r, 'Pending')",
                    P("@e", employeeId), P("@f", Iso(dateFrom)), P("@t", Iso(dateTo)), P("@r", reason))
            Dim requestId As Integer = GetLastInsertedID()

            LogActivity("Leave", "Filed leave request", requestId)
            CommitTransaction()
            Return requestId
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Function

    ' An employee edits their own request, and only while nobody has ruled on
    ' it yet.
    Public Sub UpdateLeaveRequest(requestId As Integer, employeeId As Integer, dateFrom As Date, dateTo As Date, reason As String)
        CheckRequest(employeeId, dateFrom, dateTo, reason, requestId)

        BeginTransaction()
        Try
            Dim changed As Integer = Execute("UPDATE tblleaverequests SET datefrom = @f, dateto = @t, reason = @r " &
                                             "WHERE id = @id AND employeeid = @e AND status = 'Pending'",
                                             P("@f", Iso(dateFrom)), P("@t", Iso(dateTo)), P("@r", reason),
                                             P("@id", requestId), P("@e", employeeId))
            If changed = 0 Then
                Throw New ApplicationException("This leave request has already been reviewed, so it can no longer be changed.")
            End If

            LogActivity("Leave", "Updated leave request", requestId)
            CommitTransaction()
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Sub

    Public Sub DeleteLeaveRequest(requestId As Integer, employeeId As Integer)
        BeginTransaction()
        Try
            Dim deleted As Integer = Execute("DELETE FROM tblleaverequests WHERE id = @id AND employeeid = @e AND status = 'Pending'",
                                             P("@id", requestId), P("@e", employeeId))
            If deleted = 0 Then
                Throw New ApplicationException("This leave request has already been reviewed, so it can no longer be deleted.")
            End If

            LogActivity("Leave", "Deleted leave request", requestId)
            CommitTransaction()
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Sub

    ' An admin approves a request, possibly with adjusted dates, and the days
    ' it covers are marked On Leave. Returns how many days were marked: a day
    ' the employee actually worked, or one already marked On Leave, is left
    ' alone. Only an Absent day, or no record at all, becomes On Leave.
    Public Function ApproveLeave(requestId As Integer, dateFrom As Date, dateTo As Date) As Integer
        If dateTo < dateFrom Then
            Throw New ApplicationException("The 'To' date can't be earlier than the 'From' date.")
        End If

        Dim marked As Integer = 0

        BeginTransaction()
        Try
            Dim changed As Integer = Execute("UPDATE tblleaverequests SET datefrom = @f, dateto = @t, status = 'Approved' " &
                                             "WHERE id = @id AND status = 'Pending'",
                                             P("@f", Iso(dateFrom)), P("@t", Iso(dateTo)), P("@id", requestId))
            If changed = 0 Then
                Throw New ApplicationException("This leave request is no longer pending.")
            End If

            Dim employeeId As Integer = CInt(GetValue("SELECT employeeid FROM tblleaverequests WHERE id = @id", P("@id", requestId)))

            For offset As Integer = 0 To CInt(DateDiff(DateInterval.Day, dateFrom, dateTo))
                Dim on_ As String = Iso(dateFrom.AddDays(offset))
                Dim current As Object = GetValue("SELECT status FROM tblattendance WHERE employeeid = @e AND date = @d",
                                                 P("@e", employeeId), P("@d", on_))

                If current Is Nothing Then
                    Execute("INSERT INTO tblattendance (employeeid, date, status, timein, timeout) VALUES (@e, @d, 'On Leave', '00:00:00', '00:00:00')",
                            P("@e", employeeId), P("@d", on_))
                    marked += 1
                ElseIf current.ToString() = "Absent" Then
                    Execute("UPDATE tblattendance SET status = 'On Leave', timein = '00:00:00', timeout = '00:00:00' WHERE employeeid = @e AND date = @d",
                            P("@e", employeeId), P("@d", on_))
                    marked += 1
                End If
            Next

            LogActivity("Leave", "Approved leave request", requestId)
            CommitTransaction()
            Return marked
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Function

    Public Sub RejectLeave(requestId As Integer)
        BeginTransaction()
        Try
            Dim changed As Integer = Execute("UPDATE tblleaverequests SET status = 'Rejected' WHERE id = @id AND status = 'Pending'",
                                             P("@id", requestId))
            If changed = 0 Then
                Throw New ApplicationException("This leave request is no longer pending.")
            End If

            LogActivity("Leave", "Rejected leave request", requestId)
            CommitTransaction()
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Sub

    ' What an employee may not do when filing or editing a request.
    Private Sub CheckRequest(employeeId As Integer, dateFrom As Date, dateTo As Date, reason As String, excludeId As Integer)
        If reason Is Nothing OrElse reason.Trim() = "" Then
            Throw New ApplicationException("A reason is required.")
        End If
        If reason.Length > MaxReasonLength Then
            Throw New ApplicationException("The reason can be at most " & MaxReasonLength & " characters.")
        End If
        If dateFrom > dateTo Then
            Throw New ApplicationException("The 'From' date cannot be later than the 'To' date.")
        End If

        If CInt(GetValue("SELECT COUNT(*) FROM tblleaverequests WHERE employeeid = @e AND status IN ('Pending', 'Approved') " &
                         "AND id <> @id AND datefrom <= @t AND dateto >= @f",
                         P("@e", employeeId), P("@id", excludeId), P("@f", Iso(dateFrom)), P("@t", Iso(dateTo)))) > 0 Then
            Throw New ApplicationException("These dates overlap another pending or approved leave request.")
        End If
    End Sub

    Private Function Iso(value As Date) As String
        Return value.ToString("yyyy-MM-dd")
    End Function

End Module
