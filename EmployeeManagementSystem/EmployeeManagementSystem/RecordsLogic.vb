' Departments, positions, payroll and attendance. These touch one table each,
' so they are simpler than the employee and leave operations, but they share
' the same shape: the rule lives here rather than in a button handler, it is
' raised as ApplicationException with a message written for the reader, and
' every change leaves a line in the activity trail.
Module RecordsLogic

    ' ---- Departments -------------------------------------------------------

    ' Pass 0 as departmentId to add. Returns the id, new when adding.
    Public Function SaveDepartment(departmentId As Integer, name As String) As Integer
        Dim adding As Boolean = departmentId <= 0
        name = If(name, "").Trim()

        If name = "" Then
            Throw New ApplicationException("A department name is required.")
        End If
        If CInt(GetValue("SELECT COUNT(*) FROM tbldepartment WHERE deptname = @n AND id <> @id",
                         P("@n", name), P("@id", If(adding, -1, departmentId)))) > 0 Then
            Throw New ApplicationException("A department with this name already exists.")
        End If

        BeginTransaction()
        Try
            If adding Then
                Execute("INSERT INTO tbldepartment (deptname) VALUES (@n)", P("@n", name))
                departmentId = GetLastInsertedID()
            Else
                Execute("UPDATE tbldepartment SET deptname = @n WHERE id = @id", P("@n", name), P("@id", departmentId))
            End If

            LogActivity("Departments", If(adding, "Added department", "Updated department"), departmentId)
            CommitTransaction()
            Return departmentId
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Function

    Public Sub DeleteDepartment(departmentId As Integer)
        ' Positions and employees keep their department, so the foreign keys
        ' would refuse this anyway. Saying why is friendlier than the error.
        Dim positions As Integer = CInt(GetValue("SELECT COUNT(*) FROM tblposition WHERE departmentid = @id", P("@id", departmentId)))
        Dim employees As Integer = CInt(GetValue("SELECT COUNT(*) FROM tblemployee WHERE departmentid = @id", P("@id", departmentId)))
        If positions > 0 Or employees > 0 Then
            Throw New ApplicationException("This department still has " & positions & " position(s) and " & employees &
                                           " employee(s). Move or delete them before deleting the department.")
        End If

        BeginTransaction()
        Try
            Execute("DELETE FROM tbldepartment WHERE id = @id", P("@id", departmentId))
            LogActivity("Departments", "Deleted department", departmentId)
            CommitTransaction()
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Sub

    ' ---- Positions ---------------------------------------------------------

    Public Function SavePosition(positionId As Integer, title As String, departmentId As Integer) As Integer
        Dim adding As Boolean = positionId <= 0
        title = If(title, "").Trim()

        If title = "" Then
            Throw New ApplicationException("A position title is required.")
        End If
        If CInt(GetValue("SELECT COUNT(*) FROM tbldepartment WHERE id = @d", P("@d", departmentId))) = 0 Then
            Throw New ApplicationException("Pick a department for this position.")
        End If
        If CInt(GetValue("SELECT COUNT(*) FROM tblposition WHERE positiontitle = @t AND departmentid = @d AND id <> @id",
                         P("@t", title), P("@d", departmentId), P("@id", If(adding, -1, positionId)))) > 0 Then
            Throw New ApplicationException("This department already has a position with that title.")
        End If

        If Not adding Then
            ' Employees store the position's department too, so moving a
            ' position would leave the people holding it mismatched.
            Dim holders As Integer = CInt(GetValue("SELECT COUNT(*) FROM tblemployee WHERE positionid = @id AND departmentid <> @d",
                                                   P("@id", positionId), P("@d", departmentId)))
            If holders > 0 Then
                Throw New ApplicationException("This position is held by " & holders & " employee(s) in its current department. " &
                                               "Move them to another position before changing its department.")
            End If
        End If

        BeginTransaction()
        Try
            If adding Then
                Execute("INSERT INTO tblposition (positiontitle, departmentid) VALUES (@t, @d)", P("@t", title), P("@d", departmentId))
                positionId = GetLastInsertedID()
            Else
                Execute("UPDATE tblposition SET positiontitle = @t, departmentid = @d WHERE id = @id",
                        P("@t", title), P("@d", departmentId), P("@id", positionId))
            End If

            LogActivity("Positions", If(adding, "Added position", "Updated position"), positionId)
            CommitTransaction()
            Return positionId
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Function

    Public Sub DeletePosition(positionId As Integer)
        Dim employees As Integer = CInt(GetValue("SELECT COUNT(*) FROM tblemployee WHERE positionid = @id", P("@id", positionId)))
        If employees > 0 Then
            Throw New ApplicationException("This position is held by " & employees &
                                           " employee(s). Move them to another position before deleting it.")
        End If

        BeginTransaction()
        Try
            Execute("DELETE FROM tblposition WHERE id = @id", P("@id", positionId))
            LogActivity("Positions", "Deleted position", positionId)
            CommitTransaction()
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Sub

    ' ---- Payroll -----------------------------------------------------------

    Public Function SavePayroll(payrollId As Integer, employeeId As Integer, paymentDate As Date,
                                salary As Decimal, allowance As Decimal, tax As Decimal) As Integer
        Dim adding As Boolean = payrollId <= 0

        If CInt(GetValue("SELECT COUNT(*) FROM tblemployee WHERE id = @id", P("@id", employeeId))) = 0 Then
            Throw New ApplicationException("Employee " & employeeId & " was not found.")
        End If

        Dim net As Decimal = salary + allowance - tax
        If net < 0 Then
            Throw New ApplicationException("Tax can't be more than the salary plus allowance.")
        End If

        BeginTransaction()
        Try
            If adding Then
                Execute("INSERT INTO tblpayroll (employeeid, paymentdate, allowance, tax, netsalary) VALUES (@e, @d, @a, @t, @n)",
                        P("@e", employeeId), P("@d", paymentDate.ToString("yyyy-MM-dd")),
                        P("@a", allowance), P("@t", tax), P("@n", net))
                payrollId = GetLastInsertedID()
            Else
                Execute("UPDATE tblpayroll SET employeeid = @e, paymentdate = @d, allowance = @a, tax = @t, netsalary = @n WHERE id = @id",
                        P("@e", employeeId), P("@d", paymentDate.ToString("yyyy-MM-dd")),
                        P("@a", allowance), P("@t", tax), P("@n", net), P("@id", payrollId))
            End If

            LogActivity("Payroll", If(adding, "Added payroll record", "Updated payroll record"), payrollId)
            CommitTransaction()
            Return payrollId
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Function

    Public Sub DeletePayroll(payrollId As Integer)
        BeginTransaction()
        Try
            Execute("DELETE FROM tblpayroll WHERE id = @id", P("@id", payrollId))
            LogActivity("Payroll", "Deleted payroll record", payrollId)
            CommitTransaction()
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Sub

    ' ---- Attendance --------------------------------------------------------

    Public Function SaveAttendance(attendanceId As Integer, employeeId As Integer, on_ As Date,
                                   status As String, timeIn As TimeSpan, timeOut As TimeSpan) As Integer
        Dim adding As Boolean = attendanceId <= 0
        Dim hasTimes As Boolean = (status = "Present" Or status = "Late")

        If Not hasTimes Then
            timeIn = TimeSpan.Zero
            timeOut = TimeSpan.Zero
        End If

        ' A time out of 00:00 means the employee has not clocked out yet.
        If hasTimes AndAlso timeOut <> TimeSpan.Zero AndAlso timeOut < timeIn Then
            Throw New ApplicationException("Time out can't be earlier than time in.")
        End If

        ' One record per employee per day, which the database enforces too.
        If CInt(GetValue("SELECT COUNT(*) FROM tblattendance WHERE employeeid = @e AND date = @d AND id <> @id",
                         P("@e", employeeId), P("@d", on_.ToString("yyyy-MM-dd")),
                         P("@id", If(adding, -1, attendanceId)))) > 0 Then
            Throw New ApplicationException("This employee already has an attendance record for this date.")
        End If

        BeginTransaction()
        Try
            If adding Then
                Execute("INSERT INTO tblattendance (employeeid, date, status, timein, timeout) VALUES (@e, @d, @s, @in, @out)",
                        P("@e", employeeId), P("@d", on_.ToString("yyyy-MM-dd")), P("@s", status),
                        P("@in", timeIn.ToString("hh\:mm\:ss")), P("@out", timeOut.ToString("hh\:mm\:ss")))
                attendanceId = GetLastInsertedID()
            Else
                Execute("UPDATE tblattendance SET employeeid = @e, date = @d, status = @s, timein = @in, timeout = @out WHERE id = @id",
                        P("@e", employeeId), P("@d", on_.ToString("yyyy-MM-dd")), P("@s", status),
                        P("@in", timeIn.ToString("hh\:mm\:ss")), P("@out", timeOut.ToString("hh\:mm\:ss")), P("@id", attendanceId))
            End If

            LogActivity("Attendance", If(adding, "Added attendance", "Updated attendance"), attendanceId)
            CommitTransaction()
            Return attendanceId
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Function

    Public Sub DeleteAttendance(attendanceId As Integer)
        BeginTransaction()
        Try
            Execute("DELETE FROM tblattendance WHERE id = @id", P("@id", attendanceId))
            LogActivity("Attendance", "Deleted attendance", attendanceId)
            CommitTransaction()
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Sub

End Module
