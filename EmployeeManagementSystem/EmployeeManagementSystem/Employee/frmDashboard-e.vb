Public Class frmDashboard_e

    Private ReadOnly timer As New Timer()

    Private Sub frmDashboard_e_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()
        switchPanel(frmHome_e)
        labelclickedE(lblhome)
        UpdateDateTime()

        timer.Interval = 1000
        AddHandler timer.Tick, AddressOf Timer_Tick
        timer.Start()
        LoadEmployeeInfo()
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
        labelclickedE(lblhome)
        switchPanel(frmHome_e)
        lbltitle.Text = Greeting()
        frmHome_e.fill()
    End Sub

    Private Sub lblprofile_Click(sender As Object, e As EventArgs) Handles lblprofile.Click, icoprofile.Click
        labelclickedE(lblprofile)
        switchPanel(frmProfile)
        lbltitle.Text = "My profile"
        frmProfile.clearfields()
    End Sub

    Private Sub lblleave_Click(sender As Object, e As EventArgs) Handles lblleave.Click, icoleave.Click
        labelclickedE(lblleave)
        switchPanel(frmLeave_e)
        lbltitle.Text = "Leave"
        frmLeave_e.clearfields()
        frmLeave_e.loadform()
        frmLeave_e.fill()
        frmLeave_e.loadform()
    End Sub

    Private Sub lblattendance_Click(sender As Object, e As EventArgs) Handles lblattendance.Click, icoattendance.Click
        labelclickedE(lblattendance)
        switchPanel(frmAttendance_e)
        lbltitle.Text = "Attendance"
        frmAttendance_e.clearfields()
        frmAttendance_e.fill()
    End Sub

    Private Sub lbllogout_Click(sender As Object, e As EventArgs) Handles lbllogout.Click, icologout.Click
        If MsgBox("Are you sure you want to log out?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            Me.Hide()
            LoginForm.Show()
            loggedinemployeeid = 0
        Else
            Exit Sub
        End If
    End Sub

    Public Sub LoadEmployeeInfo()
        GetQuery("SELECT e.firstname, e.lastname, p.positiontitle FROM tblemployee e INNER JOIN tblposition p ON e.positionid = p.id WHERE e.id = @id", "tblemployee", P("@id", loggedinemployeeid))

        If ds.Tables("tblemployee").Rows.Count > 0 Then
            Dim row = ds.Tables("tblemployee").Rows(0)
            lblempname.Text = row("firstname").ToString() & " " & row("lastname").ToString()
            lblempp.Text = row("positiontitle").ToString()
        End If
    End Sub
    

    ' The login form is only hidden after signing in, so closing this window
    ' has to end the program; otherwise it keeps running in the background.
    Private Sub frmDashboard_e_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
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
        Dim who As String = lblempname.Text.Trim()
        If who.Length = 0 OrElse who = "Name" Then Return part
        Return part & ", " & who.Split(" "c)(0)
    End Function

End Class
