' Employee operations. An employee, the login that signs them in and the
' history of where they have worked are three tables that have to agree, so
' each operation here runs in a single transaction. Rule violations are
' thrown as ApplicationException with a message that can be shown to the user
' as it is; the forms only check their own controls before calling in.
Module EmployeeLogic

    ' Everything a save needs, so the form is not passing twelve arguments.
    Public Class EmployeeDetails
        Public FirstName As String
        Public LastName As String
        Public Sex As String
        Public MaritalStatus As String
        Public DateOfBirth As Date
        Public PositionID As Integer
        Public DepartmentID As Integer
        Public Salary As Decimal
        Public Username As String
        Public Password As String      ' blank on an update keeps the current one
        Public Role As String
    End Class

    Public Function HasLogin(employeeId As Integer) As Boolean
        Return CInt(GetValue("SELECT COUNT(*) FROM tbllogin WHERE employeeid = @id", P("@id", employeeId))) > 0
    End Function

    Public Function IsAdmin(employeeId As Integer) As Boolean
        Return CInt(GetValue("SELECT COUNT(*) FROM tbllogin WHERE employeeid = @id AND role = 'Admin'", P("@id", employeeId))) > 0
    End Function

    ' Writes an employee with their login, and records a history line whenever
    ' their position or department actually changes. Pass 0 as employeeId to
    ' add. Returns the employee id, which is new when adding.
    Public Function SaveEmployee(employeeId As Integer, d As EmployeeDetails) As Integer
        Dim adding As Boolean = employeeId <= 0

        If d.Salary < 0 Then
            Throw New ApplicationException("The salary cannot be negative.")
        End If
        If d.Username Is Nothing OrElse d.Username.Trim() = "" Then
            Throw New ApplicationException("A username is required.")
        End If
        If adding AndAlso (d.Password Is Nothing OrElse d.Password = "") Then
            Throw New ApplicationException("A new employee needs a password.")
        End If

        If CInt(GetValue("SELECT COUNT(*) FROM tbllogin WHERE username = @u AND employeeid <> @id",
                         P("@u", d.Username.Trim()), P("@id", If(adding, -1, employeeId)))) > 0 Then
            Throw New ApplicationException("That username is already taken.")
        End If

        ' The last Admin has to stay an Admin, or nobody can get back in.
        If Not adding AndAlso d.Role <> "Admin" Then
            If employeeId = loggedinadminid Then
                Throw New ApplicationException("You can't remove the Admin role from your own account.")
            End If
            If IsAdmin(employeeId) AndAlso AdminCount(employeeId) = 0 Then
                Throw New ApplicationException("At least one account must keep the Admin role.")
            End If
        End If

        Dim changedOn As String = Now.ToString("yyyy-MM-dd")
        Dim dob As String = d.DateOfBirth.ToString("yyyy-MM-dd")

        BeginTransaction()
        Try
            If adding Then
                Execute("INSERT INTO tblemployee (firstname, lastname, sex, maritalstatus, dob, positionid, departmentid, salary) " &
                        "VALUES (@f, @l, @sex, @ms, @dob, @pos, @dept, @salary)",
                        P("@f", d.FirstName), P("@l", d.LastName), P("@sex", d.Sex), P("@ms", d.MaritalStatus),
                        P("@dob", dob), P("@pos", d.PositionID), P("@dept", d.DepartmentID), P("@salary", d.Salary))
                employeeId = GetLastInsertedID()

                Execute("INSERT INTO tbllogin (employeeid, username, password, role) VALUES (@id, @u, @p, @r)",
                        P("@id", employeeId), P("@u", d.Username), P("@p", HashPassword(d.Password)), P("@r", d.Role))

                Execute("INSERT INTO tblemployeehistory (employeeid, oldpositionid, olddepartmentid, newpositionid, newdepartmentid, datechanged) " &
                        "VALUES (@id, NULL, NULL, @pos, @dept, @d)",
                        P("@id", employeeId), P("@pos", d.PositionID), P("@dept", d.DepartmentID), P("@d", changedOn))
            Else
                ' A history line belongs only to a real move, not to every save.
                GetQuery("SELECT positionid, departmentid FROM tblemployee WHERE id = @id", "employee_before", P("@id", employeeId))
                If ds.Tables("employee_before").Rows.Count = 0 Then
                    Throw New ApplicationException("That employee no longer exists.")
                End If

                Dim oldPosId As Integer = CInt(ds.Tables("employee_before").Rows(0)("positionid"))
                Dim oldDeptId As Integer = CInt(ds.Tables("employee_before").Rows(0)("departmentid"))
                If oldPosId <> d.PositionID Or oldDeptId <> d.DepartmentID Then
                    Execute("INSERT INTO tblemployeehistory (employeeid, oldpositionid, olddepartmentid, newpositionid, newdepartmentid, datechanged) " &
                            "VALUES (@id, @op, @od, @np, @nd, @d)",
                            P("@id", employeeId), P("@op", oldPosId), P("@od", oldDeptId),
                            P("@np", d.PositionID), P("@nd", d.DepartmentID), P("@d", changedOn))
                End If

                Execute("UPDATE tblemployee SET firstname = @f, lastname = @l, sex = @sex, maritalstatus = @ms, dob = @dob, " &
                        "positionid = @pos, departmentid = @dept, salary = @salary WHERE id = @id",
                        P("@f", d.FirstName), P("@l", d.LastName), P("@sex", d.Sex), P("@ms", d.MaritalStatus),
                        P("@dob", dob), P("@pos", d.PositionID), P("@dept", d.DepartmentID), P("@salary", d.Salary), P("@id", employeeId))

                If HasLogin(employeeId) Then
                    Execute("UPDATE tbllogin SET username = @u, role = @r WHERE employeeid = @id",
                            P("@u", d.Username), P("@r", d.Role), P("@id", employeeId))
                    ' A blank password box keeps the current password.
                    If d.Password <> "" Then
                        Execute("UPDATE tbllogin SET password = @p WHERE employeeid = @id",
                                P("@p", HashPassword(d.Password)), P("@id", employeeId))
                    End If
                Else
                    Execute("INSERT INTO tbllogin (employeeid, username, password, role) VALUES (@id, @u, @p, @r)",
                            P("@id", employeeId), P("@u", d.Username), P("@p", HashPassword(d.Password)), P("@r", d.Role))
                End If
            End If

            LogActivity("Employees", If(adding, "Added employee", "Updated employee"), employeeId)
            CommitTransaction()
            Return employeeId
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Function

    ' Removes an employee. Their login, attendance, leave and payroll go with
    ' them through the foreign keys.
    Public Sub DeleteEmployee(employeeId As Integer)
        If employeeId = loggedinadminid Then
            Throw New ApplicationException("You can't delete your own account while logged in.")
        End If
        If IsAdmin(employeeId) AndAlso AdminCount(employeeId) = 0 Then
            Throw New ApplicationException("This is the last Admin account and can't be deleted.")
        End If

        BeginTransaction()
        Try
            Execute("DELETE FROM tblemployee WHERE id = @id", P("@id", employeeId))

            LogActivity("Employees", "Deleted employee", employeeId)
            CommitTransaction()
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Sub

    ' Changes an employee's own password, once the old one has been checked.
    Public Sub ChangePassword(employeeId As Integer, newPassword As String)
        If newPassword Is Nothing OrElse newPassword.Length < MinPasswordLength Then
            Throw New ApplicationException("The new password must be at least " & MinPasswordLength & " characters.")
        End If

        BeginTransaction()
        Try
            Execute("UPDATE tbllogin SET password = @p WHERE employeeid = @id",
                    P("@p", HashPassword(newPassword)), P("@id", employeeId))

            LogActivity("Profile", "Changed password", employeeId)
            CommitTransaction()
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Sub

End Module
