Public Class frmDashboard_a
    Private ReadOnly timer As New Timer()

    Private Sub Dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()
        switchPanel(frmHome)
        labelclickedA(lblhome)
        UpdateDateTime()

        timer.Interval = 1000
        AddHandler timer.Tick, AddressOf Timer_Tick
        timer.Start()
        LoadAdminInfo()
        lbltitle.Text = Greeting()
    End Sub

    Private Sub Timer_Tick(sender As Object, e As EventArgs)
        UpdateDateTime()
    End Sub

    Private Sub UpdateDateTime()
        lbldate.Text = DateTime.Now.ToString("dddd, MMMM d, yyyy")
        lbltime.Text = DateTime.Now.ToString("h:mm:ss tt")
    End Sub

    Public Sub switchPanel(frm As Form)
        Panel2.Controls.Clear()
        frm.TopLevel = False
        Panel2.Controls.Add(frm)
        frm.Dock = DockStyle.Fill
        frm.Show()
    End Sub

    Private Sub lblhome_Click(sender As Object, e As EventArgs) Handles lblhome.Click, icohome.Click
        labelclickedA(lblhome)
        switchPanel(frmHome)
        lbltitle.Text = Greeting()
        frmHome.fill()
    End Sub

    Private Sub lblemployee_Click(sender As Object, e As EventArgs) Handles lblemployee.Click, icoemployee.Click
        labelclickedA(lblemployee)
        switchPanel(frmEmployee)
        lbltitle.Text = "Employees"
        frmEmployee.clearfields()
        frmEmployee.fill()
        frmEmployee.fillDepartments()
        frmEmployee.loadform()
    End Sub

    Private Sub lbldepartment_Click(sender As Object, e As EventArgs) Handles lbldepartment.Click, icodepartment.Click
        labelclickedA(lbldepartment)
        switchPanel(frmDepartment)
        lbltitle.Text = "Departments"
        frmDepartment.clearfields()
        frmDepartment.fill()
        frmDepartment.loadform()
    End Sub

    Private Sub lblposition_Click(sender As Object, e As EventArgs) Handles lblposition.Click, icoposition.Click
        labelclickedA(lblposition)
        switchPanel(frmPosition)
        lbltitle.Text = "Positions"
        frmPosition.clearFields()
        frmPosition.fillDepartments()
        frmPosition.fill()
        frmPosition.loadform()
    End Sub

    Private Sub lblattendance_Click(sender As Object, e As EventArgs) Handles lblattendance.Click, icoattendance.Click
        labelclickedA(lblattendance)
        switchPanel(frmAttendance)
        lbltitle.Text = "Attendance"
        frmAttendance.clearfields()
        frmAttendance.fillEmployeeList()
        frmAttendance.fill()
    End Sub

    Private Sub lblleave_Click(sender As Object, e As EventArgs) Handles lblleave.Click, icoleave.Click
        labelclickedA(lblleave)
        switchPanel(frmLeave)
        lbltitle.Text = "Leave"
        frmLeave.clearfields()
        frmLeave.fill()
        frmLeave.loadform()
    End Sub

    Private Sub lbllog_Click(sender As Object, e As EventArgs) Handles lbllog.Click, icolog.Click
        labelclickedA(lbllog)
        switchPanel(frmActivityLog)
        lbltitle.Text = "Activity log"
        frmActivityLog.loadform()
    End Sub

    Private Sub lblpayroll_Click(sender As Object, e As EventArgs) Handles lblpayroll.Click, icopayroll.Click
        labelclickedA(lblpayroll)
        switchPanel(frmPayroll)
        lbltitle.Text = "Payroll"
        frmPayroll.clearFields()
        frmPayroll.fillEmployeeList()
        frmPayroll.fill()
        frmPayroll.loadform()
    End Sub

    Private Sub lbllogout_Click(sender As Object, e As EventArgs) Handles lbllogout.Click, icologout.Click
        If MsgBox("Are you sure you want to log out?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            Me.Hide()
            LoginForm.Show()
            loggedinadminid = 0
        Else
            Exit Sub
        End If
    End Sub

    Public Sub LoadAdminInfo()
        GetQuery("SELECT e.firstname, e.lastname, p.positiontitle FROM tblemployee e INNER JOIN tblposition p ON e.positionid = p.id WHERE e.id = @id", "admininfo", P("@id", loggedinadminid))

        If ds.Tables("admininfo").Rows.Count > 0 Then
            Dim row = ds.Tables("admininfo").Rows(0)
            lbladminname.Text = row("firstname").ToString() & " " & row("lastname").ToString()
            lbladminp.Text = row("positiontitle").ToString()
        End If
    End Sub

    ' The login form is only hidden after signing in, so closing this window
    ' has to end the program; otherwise it keeps running in the background.
    Private Sub frmDashboard_a_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Application.Exit()
    End Sub

    ' Window resizing. Holds the window to the size this layout was drawn
    ' for, and keeps the drawn panels in step with the anchored ones.
    Private Sub ResponsiveLoad(sender As Object, e As EventArgs) Handles MyBase.Load
        Responsive.Hold(Me)
        Responsive.Follow(Me.RectangleShape1, Responsive.Follows.Height)
    End Sub

    ' The headline on the dashboard page: the reference greets the person by
    ' name rather than repeating the word "Dashboard".
    Private Function Greeting() As String
        Dim hour As Integer = DateTime.Now.Hour
        Dim part As String = If(hour < 12, "Good morning", If(hour < 18, "Good afternoon", "Good evening"))
        Dim who As String = lbladminname.Text.Trim()
        If who.Length = 0 OrElse who = "Name" Then Return part
        Return part & ", " & who.Split(" "c)(0)
    End Function

End Class
